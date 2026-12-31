using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Placements;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations;

internal static class PlaceTypes
{
    public static TypeContext TypeOf(this PlaceContext context, INamedTypeSymbol namedTypeSymbol)
    {
        ConceptMap conceptMap = context.Get<ConceptMap>();
        return new TypeContext(namedTypeSymbol, conceptMap.PlaceOf(namedTypeSymbol), conceptMap, context.AppModel);
    }
}
