using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Filters;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

public abstract record TypeSelector(Type Type, FilterTrait? Trait): Selector
{
    private protected override IReadOnlyList<Type> OwnConcepts => [Type];

    private Asked? Filter => Trait is null ? null : new Asked(Type, Trait);

    protected abstract bool Matches(TypeContext type, TypeContext subject);

    private protected override bool? Includes(Place place)
    {
        return Operation.And.HoldsIfKnown([Holds(place), Trait?.Reaches(place, Type)]);
    }

    private protected virtual bool? Holds(Place place)
    {
        return null;
    }

    protected override bool Check(TypeContext type, TypeContext subject)
    {
        return Matches(type, subject) && Filter?.Matches(type) != false;
    }

    private protected override IEnumerable<ITypeFilter> OwnFilters()
    {
        return Filter is null ? [] : [Filter];
    }

    private protected override string Describe()
    {
        if(Trait is null)
        {
            return Phrase;
        }
        return Trait.IsJoined && Trait.Operation != Operation.Not ? $"{Phrase}{Trait}" : $"{Phrase}({Trait})";
    }
}
