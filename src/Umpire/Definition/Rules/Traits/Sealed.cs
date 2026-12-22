namespace Umpire.Definition.Rules.Traits;

public sealed record Sealed: RuleTrait
{
    public override bool Fits(TypeContext context)
    {
        return context.NamedTypeSymbol.IsSealed;
    }
}
