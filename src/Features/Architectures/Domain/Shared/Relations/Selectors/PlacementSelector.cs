using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal sealed record PlacementSelector(Placement Placement): Selector
{
    private protected override IReadOnlyList<Type> OwnConcepts => [Placement.Type!];

    protected override bool Check(TypeContext type, TypeContext subject)
    {
        return Placement.Concept is IConceptResolver conceptResolver ? conceptResolver.Resolve(type.NamedTypeSymbol) : type.Place.Placement == Placement;
    }
}
