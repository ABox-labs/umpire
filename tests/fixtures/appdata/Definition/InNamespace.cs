using ABox.Umpire.Architectures.Relations;

namespace AppData.Definition;

public sealed record InNamespace(string Name): TypeTrait
{
    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.ContainingNamespace.ToDisplayString() == Name;
    }
}
