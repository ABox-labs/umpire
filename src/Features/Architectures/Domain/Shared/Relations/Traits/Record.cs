namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Record: FilterTrait
{
    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.IsRecord;
    }
}
