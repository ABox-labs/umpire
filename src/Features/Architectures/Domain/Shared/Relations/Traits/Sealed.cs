namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Sealed: Trait
{
    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.IsSealed;
    }
}
