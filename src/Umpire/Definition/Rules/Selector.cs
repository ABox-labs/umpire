using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules;

public sealed class Selector
{
    private readonly List<Type> concepts;
    private Type? under;
    private Type? other;

    internal Selector(Type concept)
    {
        concepts = [concept];
    }

    internal string Text => string.Join(" or ", concepts.Select(concept => concept.Name)) + (under is null ? "" : $" under {under.Name}") + (other is null ? "" : $" in other {other.Name}");

    internal void Add(Type concept)
    {
        concepts.Add(concept);
    }

    internal void Under(Type concept)
    {
        under = concept;
    }

    internal void InOther(Type concept)
    {
        other = concept;
    }

    internal bool Contains(Place place)
    {
        return concepts.Any(concept => place.Of(concept) is not null) && IsUnder(place);
    }

    internal bool Matches(Place place, Place subject)
    {
        return concepts.Contains(place.Concept!) && IsUnder(place) && IsInOther(place, subject);
    }

    private bool IsUnder(Place place)
    {
        return under is null || place.Of(under) is not null;
    }

    private bool IsInOther(Place place, Place subject)
    {
        return other is null || (place.Of(other) is Place otherPlace && subject.Of(other) is Place subjectPlace && otherPlace.Address != subjectPlace.Address);
    }
}
