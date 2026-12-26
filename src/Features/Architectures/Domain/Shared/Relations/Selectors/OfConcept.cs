using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record OfConcept(Type Concept): Selector
{
    public override string Text => Concept.Name;

    public override bool Selects(Place place)
    {
        return place.Concept == Concept;
    }
}
