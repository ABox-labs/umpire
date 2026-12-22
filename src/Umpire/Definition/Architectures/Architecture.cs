using Umpire.Definition.Placements;
using Umpire.Definition.Rules;

namespace Umpire.Definition.Architectures;

public abstract class Architecture
{
    public ArchitectureOptions Options()
    {
        ArchitectureOptions architectureOptions = new();
        Configure(architectureOptions);
        return architectureOptions;
    }

    public Placement Placement()
    {
        Placement placement = new();
        DefinePlacement(placement);
        return placement;
    }

    public RuleBook RuleBook(Placement placement)
    {
        RuleBook ruleBook = new();
        foreach(Descriptor descriptor in placement.Descriptors().Distinct())
        {
            ruleBook.Add(descriptor);
        }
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
