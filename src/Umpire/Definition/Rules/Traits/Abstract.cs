namespace Umpire.Definition.Rules.Traits;

public sealed record Abstract: RuleTrait
{
    public override bool Fits(TypeContext context)
    {
        return context.NamedTypeSymbol.IsAbstract;
    }
}
