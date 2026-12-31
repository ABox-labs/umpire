using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Traits;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public abstract record ConceptSelector(Type Type, Trait? Trait): Selector
{
    private protected override IReadOnlyList<Type> OwnConcepts => [Type];

    private Asked? Filter => Trait is null ? null : new Asked(Type, Trait);

    protected abstract bool Matches(TypeContext type, TypeContext subject);

    private protected override bool? Includes(Place place)
    {
        return Trait is null ? Holds(place) : Operation.And.HoldsIfKnown([Holds(place), Trait.Reaches(place, Type)]);
    }

    private protected virtual bool? Holds(Place place)
    {
        return null;
    }

    protected override bool Check(TypeContext type, TypeContext subject)
    {
        return Matches(type, subject) && Filter?.Matches(type) != false;
    }

    private protected override IEnumerable<Trait> OwnTraits()
    {
        return Filter is null ? [] : [Filter];
    }

    private protected override string Describe()
    {
        if(Trait is null)
        {
            return Phrase;
        }
        return Trait.IsJoined ? $"{Phrase}{Trait}" : $"{Phrase}({Trait})";
    }
}
