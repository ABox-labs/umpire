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
    internal ArchitectureOptions Options(ArchitectureOptions architectureOptions)
    {
        Configure(architectureOptions);
        return architectureOptions;
    }

    internal Definition Define(ArchitectureOptions architectureOptions)
    {
        RuleBook written = Written();
        Placement placement = Placement(written, architectureOptions);
        return new Definition(placement, written, RuleBook(written, placement, architectureOptions));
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

    private RuleBook Written()
    {
        RuleBook written = new();
        DefineRules(written);
        return written;
    }

    private Placement Placement(RuleBook written, ArchitectureOptions architectureOptions)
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

    private RuleBook RuleBook(RuleBook written, Placement placement, ArchitectureOptions architectureOptions)
    {
        written.Complete(architectureOptions.DefaultResultTrait);
        AddNames(written, placement);
        AddResults(written, placement);
        RuleBook ruleBook = new();
        ruleBook.AddParts<PlaceContext>(written);
        ruleBook.AddParts<TypeContext>(written);
        return ruleBook;
    }

    private void AddResults(RuleBook written, Placement placement)
    {
        foreach(Placement expecting in placement.WithResult())
        {
            written.Add(new PlacementRule(expecting) { Statement = expecting.Statement }).Evaluator = new MembersEvaluator(expecting.Result!);
        }
    }

    private void AddNames(RuleBook written, Placement placement)
    {
        foreach(Placement defined in placement.Defined())
        {
            if(defined.Options!.NameEndsWith is string suffix)
            {
                written.Add(new TypeRule(written, new PlacementSelector(defined)) { Statement = new Statement($"NameEndsWith = \"{suffix}\"", defined.Concept!.GetType()) }).Evaluator = new NameEndsWithEvaluator(suffix);
            }
        }
    }
}
