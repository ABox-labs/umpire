using ABox.Umpire.Definition.Placements;
using ABox.Umpire.Definition.Traits;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Rules;

public sealed record TypeContext(INamedTypeSymbol NamedTypeSymbol, Place Place): ITraitContext
{
    public Location Location => NamedTypeSymbol.Locations[0];

    public string ConceptName => Place.ConceptName;

    public string Name => NamedTypeSymbol.Name;
}
