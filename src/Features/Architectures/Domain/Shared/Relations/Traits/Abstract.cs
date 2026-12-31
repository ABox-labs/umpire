namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Abstract: FilterTrait
{
    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.IsAbstract;
    }
}
