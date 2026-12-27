namespace ABox.Umpire.Architectures.Rules;

internal sealed record JoinedTrait<TContext>(Operation Operation, Trait<TContext> Left, Trait<TContext> Right): Trait<TContext> where TContext : IRuleContext
{
    public override string Text => $"({Left.Text} {Operation.Name} {Right.Text})";

    public override bool Matches(TContext context)
    {
        return Operation.Holds([Left.Matches(context), Right.Matches(context)]);
    }

    internal override bool Includes<TTrait>()
    {
        return Left.Includes<TTrait>() || Right.Includes<TTrait>();
    }
}
