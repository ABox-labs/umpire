using Microsoft.CodeAnalysis;
using Umpire.Definition.Rules;
using Umpire.Definition.Traits;

namespace Umpire.Definition.Placements;

public sealed record PlaceContext(Placement Placement, string Address, Location Location, int Count, IReadOnlyList<TypeContext> TypeContexts, IReadOnlyList<INamedTypeSymbol> Strangers): ITraitContext
{
    public string ConceptName => Placement.Concept!.GetType().Name;

    public string Name => Address;
}
