using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public abstract record ConceptSelector(Type Type, Trait<TypeContext>? Trait): Selector
{
    private protected override IReadOnlyList<Type> OwnConcepts => [Type];

    protected abstract bool Matches(TypeContext type, TypeContext subject);

    private protected override bool Check(TypeContext type, TypeContext subject)
    {
        return Matches(type, subject) && (Trait is null || Trait.Matches(type));
    }

    private protected override IEnumerable<Trait<TypeContext>> OwnTraits()
    {
        return Trait is null ? [] : [Trait];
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
