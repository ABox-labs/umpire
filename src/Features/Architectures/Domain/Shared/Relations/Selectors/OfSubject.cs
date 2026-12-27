using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal sealed record OfSubject(Type Type, Trait<TypeContext>? Trait): OfConcept(Type, Trait)
{
    private protected override bool Contains(Place place)
    {
        return place.Placement.Reach.Contains(Type);
    }
}
