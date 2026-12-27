namespace ABox.Umpire.Architectures.Rules;

internal sealed record NotTrait<TContext>(Trait<TContext> Trait): Trait<TContext> where TContext : IRuleContext
{
    protected override string Phrase => $"not {Trait}";

    protected override bool Check(TContext context)
    {
        return !Trait.Matches(context);
    }

    private protected override bool Contains<TTrait>()
    {
        return Trait.Includes<TTrait>();
    }
}
