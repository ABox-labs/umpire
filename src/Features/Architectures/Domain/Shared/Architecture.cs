using System.Reflection;
using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures;

public abstract partial class Architecture
{
    protected static Contents Open => Contents.Open;

    protected static Contents Closed => Contents.Closed;

    internal ArchitectureOptions Options(ArchitectureOptions architectureOptions)
    {
        Configure(architectureOptions);
        return architectureOptions;
    }

    internal RuleBook Written()
    {
        RuleBook written = new();
        DefineRules(written);
        return written;
    }

    internal Placement Placement(RuleBook written, ArchitectureOptions architectureOptions)
    {
        Placement placement = new(architectureOptions);
        DefinePlacement(placement);
        IEnumerable<ConceptBase> namedTypes = written.Of<TypeRule>()
            .SelectMany(typeRule => typeRule.Selector.Concepts)
            .Where(type => !type.IsSubclassOf(typeof(ConceptBase)))
            .Select(type => new NamedType(type, architectureOptions.DefaultParentRules == Propagation.Ignore));
        placement.AddResolvers(new TypeConceptFinder(Assemblies()).Find().Concat(namedTypes));
        return placement;
    }

    internal RuleBook RuleBook(RuleBook written, Placement placement, ArchitectureOptions architectureOptions)
    {
        AddNames(written, placement);
        RuleBook ruleBook = new();
        ruleBook.AddParts<PlaceContext>(written);
        ruleBook.AddParts<TypeContext>(written);
        AddDefaults(ruleBook, architectureOptions);
        return ruleBook;
    }

    internal IEnumerable<Assembly> Assemblies()
    {
        for(Type type = GetType(); type != typeof(object); type = type.BaseType!)
        {
            yield return type.Assembly;
        }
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

    private void AddNames(RuleBook written, Placement placement)
    {
        foreach(Placement defined in placement.Defined())
        {
            if(defined.Options!.NameEndsWith is string suffix)
            {
                written.Add(new TypeRule(written, new PlacementSelector(defined))).Evaluator = new NameEndsWithEvaluator(suffix);
            }
        }
    }

    private void AddDefaults(RuleBook ruleBook, ArchitectureOptions architectureOptions)
    {
        RelationEvaluator[] relationEvaluators = ruleBook.Of<TypeRule>().SelectMany(typeRule => typeRule.Evaluator?.Required() ?? []).OfType<RelationEvaluator>().ToArray();
        ruleBook.Add(new DefaultRule<TypeContext>(new CoveredEvaluator(relationEvaluators, architectureOptions.DefaultUse, architectureOptions.DefaultPassedOnUse)));
        ruleBook.Add(new DefaultRule<PlaceContext>(new CountEvaluator()));
        ruleBook.Add(new DefaultRule<PlaceContext>(new ClosedEvaluator(ruleBook.Of<PlaceRule>().ToArray())));
        if(architectureOptions.DefaultUnplacedType == Verdict.Denied)
        {
            ruleBook.Add(new DefaultRule<PlaceContext>(new PlacedEvaluator()));
        }
    }
}
