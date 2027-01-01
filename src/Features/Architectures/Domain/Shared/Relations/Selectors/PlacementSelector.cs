using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal sealed record PlacementSelector(Placement Placement): Selector
{
    protected override string Phrase => Placement.Type!.Title();

    private protected override IReadOnlyList<Type> OwnConcepts => [Placement.Type!];

    private protected override string Name(string noun, string? determiner)
    {
        return Placement.Type!.Noun(noun, determiner);
    }

    protected override bool Check(TypeContext type, TypeContext subject)
    {
        return Placement.Concept is IConceptResolver conceptResolver ? conceptResolver.Resolve(type.NamedTypeSymbol) : type.Place.Placement == Placement;
    }
}
