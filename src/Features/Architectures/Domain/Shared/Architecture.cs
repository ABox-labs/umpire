using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Placements.Descriptors;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Relations.Descriptors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures;

public abstract class Architecture
{
    public ArchitectureOptions Options(ArchitectureOptions architectureOptions)
    {
        Configure(architectureOptions);
        return architectureOptions;
    }

    public Placement Placement(RuleBook ruleBook)
    {
        Placement placement = new(ruleBook);
        DefinePlacement(placement);
        return placement;
    }

    public RuleBook RuleBook(ArchitectureOptions architectureOptions)
    {
        RuleBook ruleBook = new();
        DefineRules(ruleBook);
        AddDefaults(ruleBook, architectureOptions);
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

    private void AddDefaults(RuleBook ruleBook, ArchitectureOptions architectureOptions)
    {
        RelationDescriptor[] relationDescriptors = ruleBook.Of<TypeRule>().Select(typeRule => typeRule.Condition).OfType<RelationDescriptor>().ToArray();
        ruleBook.Add(new DefaultRule<TypeContext>(new Covered(relationDescriptors, architectureOptions.DefaultUse, architectureOptions.DefaultPassedOnUse)));
        if(architectureOptions.DefaultUnplacedType == Verdict.Denied)
        {
            ruleBook.Add(new DefaultRule<PlaceContext>(new Placed()));
        }
    }
}
