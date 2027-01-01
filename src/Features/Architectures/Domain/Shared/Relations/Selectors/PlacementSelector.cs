using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal sealed record PlacementSelector(Placement Placement): Selector
{
    protected override string Phrase => Placement.Type!.Title();

    private protected override IReadOnlyList<Type> OwnConcepts => [Placement.Type!];

    protected override bool Check(TypeContext type, TypeContext subject)
    {
        return Placement.Concept is IConceptResolver conceptResolver ? conceptResolver.Resolve(type.NamedTypeSymbol) : type.Place.Placement == Placement;
    }
}
