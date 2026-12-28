using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

public sealed record PlaceContext(Placement Placement, string Address, Location Location, IReadOnlyList<string> Folders, IReadOnlyList<INamedTypeSymbol> Types, IReadOnlyList<INamedTypeSymbol> UnplacedTypes): IRuleContext
{
    public string ConceptName => Placement.Concept!.GetType().Name;

    public string Name => Address;

    public string FixTarget => $"the contents of '{Name}'";

    internal bool IsFolder => !Placement.Group || Folders.Contains(Address);

    public string Description => UnplacedTypes.Count == 0 ? $"place '{Name}'" : $"place '{Name}' with unplaced types {string.Join(", ", UnplacedTypes.Select(namedTypeSymbol => namedTypeSymbol.Name).Order(StringComparer.Ordinal))}";

    bool IRuleContext.Replaces(Type near, Type far)
    {
        return Placement.Reach.Replaces(near, far);
    }
}
