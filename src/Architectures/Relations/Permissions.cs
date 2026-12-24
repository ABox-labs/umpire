using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Descriptors;
using ABox.Umpire.Architectures.Relations.Walk;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

internal sealed class Permissions(IReadOnlyList<RelationDescriptor> relationDescriptors, Verdict defaultPassedOnUse)
{
    private readonly Dictionary<Place, HashSet<Place>> passedOn = new();

    public bool Permits(TypeUse typeUse)
    {
        return relationDescriptors.Any(relationDescriptor => relationDescriptor.Permits(typeUse) && relationDescriptor.Covers(typeUse.Subject.Place, typeUse.Used.Place)) || (!typeUse.IsExposed && IsPassedOn(typeUse));
    }

    public bool IsDenied(Place subject, Place used)
    {
        return relationDescriptors.Any(relationDescriptor => relationDescriptor is Denies && relationDescriptor.Covers(subject, used));
    }

    private bool IsPassedOn(TypeUse typeUse)
    {
        if(defaultPassedOnUse == Verdict.Denied)
        {
            return false;
        }
        if(!passedOn.TryGetValue(typeUse.Subject.Place, out HashSet<Place>? reached))
        {
            reached = Reached(typeUse.Subject.Place, typeUse.Subject.ConceptMap.Places);
            passedOn.Add(typeUse.Subject.Place, reached);
        }
        return reached.Contains(typeUse.Used.Place);
    }

    private HashSet<Place> Reached(Place subject, IReadOnlyList<Place> places)
    {
        HashSet<Place> reached = new();
        Queue<Place> next = new(Targets(subject, places, relationDescriptor => relationDescriptor is Uses or Exposes));
        while(next.TryDequeue(out Place? place))
        {
            if(!IsDenied(subject, place) && reached.Add(place))
            {
                foreach(Place exposed in Targets(place, places, relationDescriptor => relationDescriptor is Exposes))
                {
                    next.Enqueue(exposed);
                }
            }
        }
        return reached;
    }

    private IEnumerable<Place> Targets(Place subject, IReadOnlyList<Place> places, Func<RelationDescriptor, bool> isLevel)
    {
        return places.Where(place => relationDescriptors.Any(relationDescriptor => isLevel(relationDescriptor) && relationDescriptor.Covers(subject, place)) && !IsDenied(subject, place));
    }
}
