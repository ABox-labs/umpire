using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record Except(Type Type, IReadOnlyList<Trait<TypeContext>> Traits): Selector
{
    private readonly OfConcept excluded = new(Type, Traits);

    public override string Text => $"except {excluded.Text}";

    internal override IEnumerable<Trait<TypeContext>> AllTraits => excluded.AllTraits;

    internal override bool Selects(TypeContext type, IReadOnlyList<Place> places, TypeContext subject)
    {
        return !excluded.Selects(type, places, subject);
    }
}
