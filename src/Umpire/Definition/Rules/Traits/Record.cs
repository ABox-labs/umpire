namespace Umpire.Definition.Rules.Traits;

public sealed record Record: RuleTrait
{
    public override bool Fits(TypeContext context)
    {
        return context.NamedTypeSymbol.IsRecord;
    }
}
