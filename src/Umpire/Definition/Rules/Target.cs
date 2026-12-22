using Microsoft.CodeAnalysis;
using Umpire.Definition.Concepts;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules;

public sealed class Target
{
    private readonly Selector selector;
    private Type? other;

    internal Target(Selector selector)
    {
        this.selector = selector;
    }

    internal string Text => selector.Text + (other is null ? "" : $" in other {other.Name}");

    public Target And<TConcept>() where TConcept : Concept
    {
        selector.Add(typeof(TConcept));
        return this;
    }

    public Target Under<TConcept>() where TConcept : Concept
    {
        selector.Narrow(typeof(TConcept));
        return this;
    }

    public Target InOther<TConcept>() where TConcept : Concept
    {
        other = typeof(TConcept);
        return this;
    }

    internal bool Matches(INamedTypeSymbol subject, INamedTypeSymbol used, ConceptMap conceptMap)
    {
        return selector.Matches(used, conceptMap) && (other is null || InOther(subject, used, conceptMap));
    }

    private bool InOther(INamedTypeSymbol subject, INamedTypeSymbol used, ConceptMap conceptMap)
    {
        Place? subjectPlace = conceptMap.PlaceOf(subject)!.Of(other!);
        Place? usedPlace = conceptMap.PlaceOf(used)!.Of(other!);
        return subjectPlace is not null && usedPlace is not null && subjectPlace.Address != usedPlace.Address;
    }
}
