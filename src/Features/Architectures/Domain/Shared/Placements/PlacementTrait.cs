using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements;

public abstract record PlacementTrait: Trait<PlacementTrait>, IPlacementTrait;
