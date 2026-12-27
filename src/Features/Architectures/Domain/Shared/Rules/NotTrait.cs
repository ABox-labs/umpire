namespace ABox.Umpire.Architectures.Rules;

internal sealed record NotTrait<TContext>(Trait<TContext> Trait): Trait<TContext> where TContext : IRuleContext
{
    public override bool Matches(TContext context)
    {
        return !Trait.Matches(context);
    }

    internal override bool Includes<TTrait>()
    {
        return Trait.Includes<TTrait>();
    }

    internal override string Describe()
    {
        return $"not {Trait}";
    }
}
