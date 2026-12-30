using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Map;

internal sealed record AppLayout(Placement Placement, IPlacementStrategy PlacementStrategy, string Folder);
