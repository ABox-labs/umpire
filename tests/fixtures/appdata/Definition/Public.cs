using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace AppData.Definition;

public sealed record Public: Trait<TypeContext>
{
    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.DeclaredAccessibility == Accessibility.Public;
    }
}
