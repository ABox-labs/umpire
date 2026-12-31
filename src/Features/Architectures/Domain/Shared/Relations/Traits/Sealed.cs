namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Sealed: FilterTrait
{
    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.IsSealed;
    }
}
