namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Record: TypeTrait
{
    protected internal override string? SentenceText => "a record";

    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.IsRecord;
    }
}
