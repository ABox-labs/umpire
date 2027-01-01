namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Record: TypeTrait
{
    private protected override string Words => "a record";

    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.IsRecord;
    }
}
