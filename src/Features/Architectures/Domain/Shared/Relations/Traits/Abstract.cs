namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Abstract: Trait
{
    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.IsAbstract;
    }
}
