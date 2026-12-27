using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Placements.Evaluators;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures;

public abstract partial class Architecture
{
    public ArchitectureOptions Options(ArchitectureOptions architectureOptions)
    {
        Configure(architectureOptions);
        return architectureOptions;
    }

    public Placement Placement(RuleBook ruleBook, ArchitectureOptions architectureOptions)
    {
        Placement placement = new(ruleBook, architectureOptions);
        DefinePlacement(placement);
        return placement;
    }

    public RuleBook RuleBook(ArchitectureOptions architectureOptions)
    {
        RuleBook ruleBook = new();
        AddRules(ruleBook);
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

    private void AddRules(RuleBook ruleBook)
    {
        RuleBook written = new();
        DefineRules(written);
        TypeRule[] typeRules = written.Of<TypeRule>().SelectMany(typeRule => typeRule.Split()).ToArray();
        ILookup<object, TypeRule> topics = typeRules.ToLookup(typeRule => typeRule.Topic);
        foreach(TypeRule typeRule in typeRules)
        {
            typeRule.SameTopic = topics[typeRule.Topic];
            ruleBook.Add(typeRule);
        }
    }

    private void AddDefaults(RuleBook ruleBook, ArchitectureOptions architectureOptions)
    {
        RelationEvaluator[] relationEvaluators = ruleBook.Of<TypeRule>().SelectMany(typeRule => typeRule.Evaluator?.Required() ?? []).OfType<RelationEvaluator>().ToArray();
        ruleBook.Add(new DefaultRule<TypeContext>(new Covered(relationEvaluators, architectureOptions.DefaultUse, architectureOptions.DefaultPassedOnUse)));
        if(architectureOptions.DefaultUnplacedType == Verdict.Denied)
        {
            ruleBook.Add(new DefaultRule<PlaceContext>(new Placed()));
        }
    }
}
