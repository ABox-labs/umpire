using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

public sealed class TypeRule: ConceptRule<TypeContext>
{
    private readonly RuleBook ruleBook;

    internal TypeRule(RuleBook ruleBook, Selector selector)
    {
        this.ruleBook = ruleBook;
        Selector = selector;
    }

    public Selector Selector
    {
        get; internal set;
    }

    internal Selector? Limit
    {
        get; set;
    }

    private protected override string Scope => Selector.Code;

    private protected override string? Written => base.Written + (Limit is null ? string.Empty : $".{Limit.Code}");

    private protected override string Described => Selector.Describe("type");

    private protected override IReadOnlyList<Type> Concepts => Selector.Concepts;

    internal Rule<TContext> For<TContext>() where TContext : IRuleContext
    {
        return (Rule)this as Rule<TContext> ?? (Rule<TContext>)(Rule)ruleBook.Add(new PlaceRule(Selector) { Author = Author });
    }

    private protected override string Title(IRuleContext subject)
    {
        return Concepts.Count == 1 ? $"{Concepts[0].Noun()} type '{subject.Name}'" : subject.Title;
    }

    private protected override bool Selects(TypeContext context)
    {
        return Selector.Selects(context, context);
    }

    private protected override IEnumerable<Rule<TypeContext>> Parts(Evaluator<TypeContext> evaluator)
    {
        return Selector.Split().Select(selector => Part(selector, evaluator));
    }

    private TypeRule Part(Selector selector, Evaluator<TypeContext> evaluator)
    {
        TypeRule part = new(ruleBook, selector);
        part.Evaluator = evaluator.IsJoined ? evaluator : evaluator.For(part);
        return part;
    }
}
