using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public abstract record ConceptSelector(Type Type, Trait<TypeContext>? Trait): Selector(Type, Trait)
{
    protected abstract bool Matches(TypeContext type, IReadOnlyList<Place> places, TypeContext subject);

    private protected override bool Check(TypeContext type, IReadOnlyList<Place> places, TypeContext subject)
    {
        return Matches(type, places, subject) && (Trait is null || Trait.Matches(type));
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
