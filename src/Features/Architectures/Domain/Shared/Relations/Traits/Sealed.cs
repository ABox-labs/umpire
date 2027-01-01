namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Sealed: TypeTrait
{
    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.IsSealed;
    }
}
