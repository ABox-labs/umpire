using Microsoft.CodeAnalysis;
using Umpire.Definition.Traits;

namespace Umpire.Definition.Placements.Traits;

public abstract record PlacementTrait: Trait<PlaceContext>
{
    public abstract Diagnostic Misfit(PlaceContext context);
}
