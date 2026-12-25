namespace ABox.Umpire.Architectures.Rules;

internal sealed class DefaultRule<TContext>: Rule<TContext> where TContext : IRuleContext
{
    public DefaultRule(Descriptor<TContext> descriptor)
    {
        Condition = descriptor;
    }

    private protected override bool Covers(TContext context)
    {
        return true;
    }
}
