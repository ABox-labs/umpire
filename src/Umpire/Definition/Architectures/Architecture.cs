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
        foreach(Placement child in Placement().Children)
        {
            foreach(Descriptor descriptor in child.Concept!.Options().Descriptors(child.Concept.GetType()))
            {
                ruleBook.Add(descriptor);
            }
        }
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
