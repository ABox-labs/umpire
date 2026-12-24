using ABox.Umpire.App.Features.Compilations.Domain.Shared;
using ABox.Umpire.Definition.Architectures;
using ABox.Umpire.Definition.Concepts;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Rules;

public sealed class RuleBook
{
    private readonly List<Rule> rules = new();

    internal RuleBook()
    {
    }

    public Rule For<TConcept>() where TConcept : Concept
    {
        Rule rule = new(new Selector(typeof(TConcept)));
        rules.Add(rule);
        return rule;
    }

    internal IEnumerable<Diagnostic> Check(IReadOnlyList<TypeContext> typeContexts, TypeUses typeUses, ArchitectureOptions architectureOptions)
    {
        return rules
            .SelectMany(rule => rule.Check(typeContexts, typeUses))
            .Concat(new RelationCheck(rules, architectureOptions).Check(typeContexts, typeUses));
    }
}
