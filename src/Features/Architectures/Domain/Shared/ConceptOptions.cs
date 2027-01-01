using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures;

public sealed class ConceptOptions(string folder)
{
    public string Folder { get; set; } = folder;

    public string? NameEndsWith
    {
        get; set;
    }

    public PlacementTrait? PlacementTrait
    {
        get; set;
    }

    public ResultTrait? ResultTrait
    {
        get; set;
    }

    public Propagation ParentRules
    {
        get; set;
    }

    public Propagation OuterRules
    {
        get; set;
    }

    public bool ApplyRulesToNested
    {
        get; set;
    }
}
