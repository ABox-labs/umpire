using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record ExceptSelector(Type Type, FilterTrait? Trait): Selector
{
    private protected override string Name(string noun, string? determiner)
    {
        return $"{Words} {Excluded.Describe(noun)}";
    }

    private OfConceptSelector Excluded => new(Type, Trait);

    protected override bool Check(TypeContext type, TypeContext subject)
    {
        return !Excluded.Selects(type, subject);
    }

    private protected override bool? Includes(Place place)
    {
        return !Excluded.Reaches(place);
    }

    private protected override IEnumerable<ITypeFilter> OwnFilters()
    {
        return Excluded.Filters();
    }
}
