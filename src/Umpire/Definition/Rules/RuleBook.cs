using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.Definition.Architectures;
using Umpire.Definition.Concepts;

namespace Umpire.Definition.Rules;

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

    internal IEnumerable<Diagnostic> Check(IReadOnlyList<TypeContext> typeContexts, TypeUses typeUses, Relation relation)
    {
        IEnumerable<Diagnostic> diagnostics = rules.SelectMany(rule => rule.Check(typeContexts, typeUses));
        return relation == Relation.Denied
            ? diagnostics.Concat(new RelationCheck(rules).Check(typeContexts, typeUses))
            : diagnostics;
    }
}
