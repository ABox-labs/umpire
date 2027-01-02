using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Deep: FilterTrait
{
    protected internal override string? SentenceText => "directly in the concept or in a nested one";

    private protected override bool ReplacesSettings => true;

    internal override bool? Includes(Place place, Type asked)
    {
        return true;
    }

    protected override bool Check(TypeContext context)
    {
        return true;
    }
}
