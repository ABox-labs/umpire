using ABox.Umpire.App.Plugins.Settings.Domain.Shared;
using ABox.Umpire.Definition.Placements;
using ABox.Umpire.Definition.Placements.Strategies;

namespace ABox.Umpire.Definition.Architectures;

public sealed class ArchitectureOptions: UmpireOptions
{
    public string? Root
    {
        get; set;
    }

    public IPlacementStrategy PlacementStrategy { get; set; } = new PathStrategy();

    public Relation Relation { get; set; } = Relation.Allowed;
}
