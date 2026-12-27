namespace ABox.Umpire.Architectures.Rules;

internal sealed record NotTrait<TContext>(Trait<TContext> Trait): Trait<TContext> where TContext : IRuleContext
{
    public override string Text => $"not {Trait.Text}";

    public override bool Matches(TContext context)
    {
        return !Trait.Matches(context);
    }
}
