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

    public Verdict DefaultUse { get; set; } = Verdict.Allowed;

    public Verdict DefaultPassedOnUse { get; set; } = Verdict.Allowed;

    public Verdict DefaultUnplacedType { get; set; } = Verdict.Allowed;
}
