using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Filters;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal record OfConceptSelector(Type Type, Trait? Trait): TypeSelector(Type, Trait)
{
    protected override string Phrase => Type.Title();

    private protected Member Member => new(Type);

    protected override bool Matches(TypeContext type, TypeContext subject)
    {
        return type.Place.Of(Type) is not null || Member.Matches(type);
    }

    private protected override bool? Holds(Place place)
    {
        return Type.IsSubclassOf(typeof(Concept)) && !Type.IsAssignableTo(typeof(IConceptResolver)) ? place.Of(Type) is not null : null;
    }

    private protected override IEnumerable<ITypeFilter> OwnFilters()
    {
        return base.OwnFilters().Prepend(Member);
    }
}
