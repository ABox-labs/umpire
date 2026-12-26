using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Relations.Walk;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

internal sealed class Permissions(IReadOnlyList<RelationEvaluator> relationEvaluators, Verdict defaultPassedOnUse)
{
    private readonly Dictionary<Place, HashSet<Place>> passedOn = new();

    public bool Permits(TypeUse typeUse)
    {
        return relationEvaluators.Any(relationEvaluator => relationEvaluator.Permits(typeUse) && relationEvaluator.Covers(typeUse.Subject.Place, typeUse.Used.Place)) || (!typeUse.IsExposed && IsPassedOn(typeUse));
    }

    public bool IsDenied(Place subject, Place used)
    {
        return relationEvaluators.Any(relationEvaluator => relationEvaluator is Denies && relationEvaluator.Covers(subject, used));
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
        Queue<Place> next = new(Targets(subject, places, relationEvaluator => relationEvaluator is Uses or Exposes));
        while(next.TryDequeue(out Place? place))
        {
            if(!IsDenied(subject, place) && reached.Add(place))
            {
                foreach(Place exposed in Targets(place, places, relationEvaluator => relationEvaluator is Exposes))
                {
                    next.Enqueue(exposed);
                }
            }
        }
        return reached;
    }

    private IEnumerable<Place> Targets(Place subject, IReadOnlyList<Place> places, Func<RelationEvaluator, bool> isLevel)
    {
        return places.Where(place => relationEvaluators.Any(relationEvaluator => isLevel(relationEvaluator) && relationEvaluator.Covers(subject, place)) && !IsDenied(subject, place));
    }
}
