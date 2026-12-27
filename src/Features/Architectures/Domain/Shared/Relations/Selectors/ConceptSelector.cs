using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public abstract record ConceptSelector(Type Concept, IReadOnlyList<Trait<TypeContext>> Traits): Selector
{
    public override string Text => Traits.Count == 0 ? Phrase : $"{Phrase}({string.Join(", ", Traits.Select(trait => trait.Text))})";

    internal override IEnumerable<Trait<TypeContext>> AllTraits => Traits;

    protected abstract string Phrase
    {
        get;
    }

    protected abstract bool Matches(IReadOnlyList<Place> places, TypeContext subject);

    internal override bool Selects(TypeContext type, IReadOnlyList<Place> places, TypeContext subject)
    {
        return Matches(places, subject) && Traits.All(trait => trait.Matches(type));
    }
}
