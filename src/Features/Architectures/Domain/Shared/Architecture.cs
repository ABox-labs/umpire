using System.Reflection;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Placements.Evaluators;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures;

public abstract partial class Architecture
{
    protected static Own Own { get; } = new();

    public ArchitectureOptions Options(ArchitectureOptions architectureOptions)
    {
        Configure(architectureOptions);
        return architectureOptions;
    }

    public Placement Placement(RuleBook ruleBook, ArchitectureOptions architectureOptions)
    {
        RuleBook written = new();
        Placement placement = new(written, architectureOptions);
        DefinePlacement(placement);
        placement.AddTypeConcepts(Assemblies());
        ruleBook.AddParts<PlaceContext>(written);
        return placement;
    }

    public RuleBook RuleBook(ArchitectureOptions architectureOptions)
    {
        RuleBook written = new();
        DefineRules(written);
        RuleBook ruleBook = new();
        ruleBook.AddParts<TypeContext>(written);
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

    private IEnumerable<Assembly> Assemblies()
    {
        for(Type type = GetType(); type != typeof(Architecture); type = type.BaseType!)
        {
            yield return type.Assembly;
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
