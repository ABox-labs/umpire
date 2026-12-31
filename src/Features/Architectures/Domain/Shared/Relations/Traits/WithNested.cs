using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record WithNested: FilterTrait
{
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
