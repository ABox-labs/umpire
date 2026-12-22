using Microsoft.CodeAnalysis;

namespace Umpire.Definition.Placements;

internal sealed class ConceptMap(Dictionary<INamedTypeSymbol, Type> concepts)
{
    public Type? ConceptOf(INamedTypeSymbol namedTypeSymbol)
    {
        return concepts.GetValueOrDefault(namedTypeSymbol);
    }

    public IEnumerable<INamedTypeSymbol> TypesOf(Type concept)
    {
        return concepts.Where(pair => pair.Value == concept).Select(pair => pair.Key);
    }
}
