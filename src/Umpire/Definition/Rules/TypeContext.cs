using Microsoft.CodeAnalysis;
using Umpire.Definition.Placements;
using Umpire.Definition.Traits;

namespace Umpire.Definition.Rules;

public sealed record TypeContext(INamedTypeSymbol NamedTypeSymbol, Place Place): ITraitContext
{
    public Location Location => NamedTypeSymbol.Locations[0];

    public string ConceptName => Place.ConceptName;

    public string Name => NamedTypeSymbol.Name;
}
