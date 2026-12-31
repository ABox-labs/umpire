namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Record: Trait
{
    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.IsRecord;
    }
}
