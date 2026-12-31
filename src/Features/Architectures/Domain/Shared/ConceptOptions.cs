using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures;

public sealed class ConceptOptions(string folder)
{
    public string Folder { get; set; } = folder;

    public string? NameEndsWith
    {
        get; set;
    }

    public IReadOnlyList<IPlacementTrait> Traits { get; set; } = [];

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
