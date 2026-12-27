using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal sealed record JoinedSelector(Operation Operation, IReadOnlyList<Selector> Sides): Selector
{
    public override string Text => $"({string.Join($" {Operation.Name} ", Sides.Select(side => side.Text))})";

    internal override IEnumerable<Trait<TypeContext>> AllTraits => Sides.SelectMany(side => side.AllTraits);

    internal override Selector Join(Operation operation, Selector selector)
    {
        return operation == Operation ? this with { Sides = [.. Sides, selector] } : base.Join(operation, selector);
    }

    internal override bool Selects(TypeContext type, IReadOnlyList<Place> places, TypeContext subject)
    {
        return Operation.Holds(Sides.Select(side => side.Selects(type, places, subject)));
    }
}
