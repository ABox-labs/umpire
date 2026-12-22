using Umpire.Definition.Placements;
using Umpire.Definition.Placements.Strategies;

namespace Umpire.Definition.Architectures;

public sealed class ArchitectureOptions
{
    public IPlacementStrategy PlacementStrategy { get; set; } = new PathStrategy();
}
