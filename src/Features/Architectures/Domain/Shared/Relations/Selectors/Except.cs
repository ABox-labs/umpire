using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record Except(Type Type, Trait<TypeContext>? Trait): Selector(Type, Trait)
{
    protected override string Phrase => $"except {Excluded.Text}";

    private OfConcept Excluded => new(Type, Trait);

    private protected override bool Check(TypeContext type, IReadOnlyList<Place> places, TypeContext subject)
    {
        return !Excluded.Selects(type, places, subject);
    }

    private protected override IEnumerable<Trait<TypeContext>> OwnTraits()
    {
        return Excluded.Traits();
    }
}
