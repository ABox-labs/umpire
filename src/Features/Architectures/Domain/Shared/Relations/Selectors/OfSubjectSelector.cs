using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal sealed record OfSubjectSelector(Type Type, FilterTrait? Trait): OfConceptSelector(Type, Trait)
{
    private protected override string Step => "For";

    private bool IncludesNested => Trait?.IncludesNested == true;

    protected override bool Matches(TypeContext type, TypeContext subject)
    {
        return type.Reach.Contains(Type, IncludesNested);
    }

    private protected override bool? Holds(Place place)
    {
        return place.Placement.Reach.Contains(Type, IncludesNested);
    }
}
