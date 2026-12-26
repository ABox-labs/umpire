using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record Under(Selector Source, Type Concept): Selector
{
    public override string Text => $"{Source.Text} under {Concept.Name}";

    public override bool Selects(Place place)
    {
        return Source.Selects(place) && place.Of(Concept) is not null;
    }

    internal override Selector And(Selector selector)
    {
        return this with { Source = Source.And(selector) };
    }
}
