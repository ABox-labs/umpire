using ABox.Umpire.Definition.Placements;
using ABox.Umpire.Definition.Rules;

namespace ABox.Umpire.Definition.Architectures;

public abstract class Architecture
{
    public ArchitectureOptions Options(ArchitectureOptions architectureOptions)
    {
        Configure(architectureOptions);
        return architectureOptions;
    }

    public Placement Placement()
    {
        Placement placement = new();
        DefinePlacement(placement);
        return placement;
    }

    public RuleBook RuleBook()
    {
        RuleBook ruleBook = new();
        DefineRules(ruleBook);
        return ruleBook;
    }

    protected virtual void Configure(ArchitectureOptions architectureOptions)
    {
    }

    protected virtual void DefinePlacement(Placement placement)
    {
    }

    protected virtual void DefineRules(RuleBook ruleBook)
    {
    }
}
