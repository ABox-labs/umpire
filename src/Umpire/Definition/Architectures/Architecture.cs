using Umpire.Definition.Placements;
using Umpire.Definition.Rules;

namespace Umpire.Definition.Architectures;

public abstract class Architecture
{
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

    protected virtual void DefinePlacement(Placement placement)
    {
    }

    protected virtual void DefineRules(RuleBook ruleBook)
    {
    }
}
