using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Relations;
using Microsoft.CodeAnalysis;

namespace AppData.Definition;

public sealed record Public: TypeTrait
{
    protected override void WriteFinding(Finding finding)
    {
        finding.Append("Public: a type that other projects can use.", 50);
    }

    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.DeclaredAccessibility == Accessibility.Public;
    }
}
