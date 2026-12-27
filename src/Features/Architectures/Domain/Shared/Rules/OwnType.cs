namespace ABox.Umpire.Architectures.Rules;

internal sealed record OwnType<TContext>: Trait<TContext> where TContext : IRuleContext
{
    protected override string Phrase => nameof(Own);

    protected override bool Check(TContext context)
    {
        return true;
    }
}
