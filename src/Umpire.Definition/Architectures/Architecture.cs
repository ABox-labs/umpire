using Umpire.Definition.Placements;
using Umpire.Definition.Rules;

namespace Umpire.Definition.Architectures;

public abstract class Architecture
{
    public Placement Placement()
    {
        Placement placement = new Placement();
        DefinePlacement(placement);
        return placement;
    }

    public RuleBook RuleBook()
    {
        RuleBook ruleBook = new RuleBook();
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
