using ABox.Umpire.App.Features.Compilations.Domain.Shared;
using ABox.Umpire.Definition.Architectures;
using ABox.Umpire.Definition.Placements;
using ABox.Umpire.Definition.Rules.Descriptors;

namespace ABox.Umpire.Definition.Rules;

internal sealed class Permissions(IReadOnlyList<Rule> rules, IReadOnlyList<Place> places, Verdict defaultPassedOnUse)
{
    private readonly Dictionary<Place, HashSet<Place>> passedOn = new();

    public bool Permits(TypeUse typeUse)
    {
        return rules.Any(rule => rule.Permits(typeUse)) || (!typeUse.IsExposed && IsPassedOn(typeUse.Subject.Place, typeUse.Used.Place));
    }

    public bool IsDenied(Place subject, Place used)
    {
        return rules.Any(rule => rule.Descriptor is Denies && rule.Covers(subject, used));
    }

    private bool IsPassedOn(Place subject, Place used)
    {
        if(defaultPassedOnUse == Verdict.Denied)
        {
            return false;
        }
        if(!passedOn.TryGetValue(subject, out HashSet<Place>? reached))
        {
            reached = Reached(subject);
            passedOn.Add(subject, reached);
        }
        return reached.Contains(used);
    }

    private HashSet<Place> Reached(Place subject)
    {
        HashSet<Place> reached = new();
        Queue<Place> next = new(Targets(subject, rule => rule.Descriptor is Uses or Exposes));
        while(next.TryDequeue(out Place? place))
        {
            if(!IsDenied(subject, place) && reached.Add(place))
            {
                foreach(Place exposed in Targets(place, rule => rule.Descriptor is Exposes))
                {
                    next.Enqueue(exposed);
                }
            }
        }
        return reached;
    }

    private IEnumerable<Place> Targets(Place subject, Func<Rule, bool> isLevel)
    {
        return places.Where(place => rules.Any(rule => isLevel(rule) && rule.Covers(subject, place)) && !IsDenied(subject, place));
    }
}
