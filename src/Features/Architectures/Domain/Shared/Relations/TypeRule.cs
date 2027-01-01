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

    internal override string Subject => Selector.Text;

    private protected override string Described => Selector.Describe("type");

    private protected override IReadOnlyList<Type> Concepts => Selector.Concepts;

    internal Rule<TContext> For<TContext>() where TContext : IRuleContext
    {
        return (Rule)this as Rule<TContext> ?? (Rule<TContext>)(Rule)ruleBook.Add(new PlaceRule(Selector));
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
