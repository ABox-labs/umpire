using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record Either(Selector Left, Selector Right): Selector
{
    public override string Text => $"({Left.Text} | {Right.Text})";

    public override bool Selects(Place place)
    {
        return Left.Selects(place) || Right.Selects(place);
    }
}
