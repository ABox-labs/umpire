namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Abstract: TypeTrait
{
    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.IsAbstract;
    }
}
