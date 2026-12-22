using Microsoft.CodeAnalysis;

namespace Umpire.Engine.App.Features.Validation.Domain;

internal sealed class ConceptMap
{
    private readonly Dictionary<INamedTypeSymbol, Type> concepts;

    public ConceptMap(Dictionary<INamedTypeSymbol, Type> concepts)
    {
        this.concepts = concepts;
    }

    public Type? ConceptOf(INamedTypeSymbol namedTypeSymbol)
    {
        return concepts.GetValueOrDefault(namedTypeSymbol);
    }

    public IEnumerable<INamedTypeSymbol> TypesOf(Type concept)
    {
        return concepts.Where(pair => pair.Value == concept).Select(pair => pair.Key);
    }
}
