using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Direct: FilterTrait
{
    protected internal override string? SentenceText => "directly in the concept";

    internal override bool? Includes(Place place, Type asked)
    {
        return place.Concept == asked;
    }

    protected override bool Check(TypeContext context)
    {
        return context.Asked is not Type asked
            || context.Place.Concept == asked
            || context.Place.Placement.Selects(asked, true, context.NamedTypeSymbol);
    }
}
