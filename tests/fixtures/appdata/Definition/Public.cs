using ABox.Umpire.Architectures.Relations;
using Microsoft.CodeAnalysis;

namespace AppData.Definition;

public sealed record Public: TypeTrait
{
    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.DeclaredAccessibility == Accessibility.Public;
    }
}
