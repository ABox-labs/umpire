using ABox.Umpire.Definition.Rules;
using ABox.Umpire.Definition.Traits;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Placements;

public sealed record PlaceContext(Placement Placement, string Address, Location Location, int Count, IReadOnlyList<TypeContext> TypeContexts, IReadOnlyList<TypeContext> Strangers): ITraitContext
{
    public string ConceptName => Placement.Concept!.GetType().Name;

    public string Name => Address;
}
