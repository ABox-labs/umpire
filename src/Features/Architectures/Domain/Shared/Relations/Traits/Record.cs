namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Record: TypeTrait
{
    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.IsRecord;
    }
}
