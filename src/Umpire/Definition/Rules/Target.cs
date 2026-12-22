using Microsoft.CodeAnalysis;
using Umpire.Definition.Concepts;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules;

public sealed class Target
{
    internal Target(Selector selector)
    {
        Selector = selector;
    }

    public Selector Selector
    {
        get;
    }

    public Type? Other
    {
        get; private set;
    }

    public string Text => Selector.Text + (Other is null ? "" : $" in other {Other.Name}");

    public Target And<TConcept>() where TConcept : Concept
    {
        Selector.Add(typeof(TConcept));
        return this;
    }

    public Target Under<TConcept>() where TConcept : Concept
    {
        Selector.Narrow(typeof(TConcept));
        return this;
    }

    public Target InOther<TConcept>() where TConcept : Concept
    {
        Other = typeof(TConcept);
        return this;
    }

    internal bool Matches(INamedTypeSymbol subject, INamedTypeSymbol used, ConceptMap conceptMap)
    {
        return Selector.Matches(used, conceptMap) && (Other is null || InOther(subject, used, conceptMap));
    }

    private bool InOther(INamedTypeSymbol subject, INamedTypeSymbol used, ConceptMap conceptMap)
    {
        Place? subjectPlace = conceptMap.PlaceOf(subject)!.Of(Other!);
        Place? usedPlace = conceptMap.PlaceOf(used)!.Of(Other!);
        return subjectPlace is not null && usedPlace is not null && subjectPlace.Address != usedPlace.Address;
    }
}
