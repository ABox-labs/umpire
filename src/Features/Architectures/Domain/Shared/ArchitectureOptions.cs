using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Placements.Strategies;
using ABox.Umpire.Architectures.Placements.Traits;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Rules.Traits;
using ABox.Umpire.Plugins.Settings;

namespace ABox.Umpire.Architectures;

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

    public Propagation DefaultParentRules { get; set; } = Propagation.Apply;

    public Propagation DefaultOuterRules { get; set; } = Propagation.Apply;

    public bool DefaultApplyRulesToNested { get; set; } = true;

    public ResultTrait DefaultResultTrait { get; set; } = new Optional();

    public PlacementTrait? DefaultPlacementTrait
    {
        get; set;
    }

    internal PlacementTrait PlacementTrait => DefaultPlacementTrait ?? (DefaultUnplacedType == Verdict.Allowed ? new Open() : new Flat());
}
