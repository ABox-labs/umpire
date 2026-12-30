using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;

namespace AppData.Definition;

public sealed record InNamespace(string Name): Trait<TypeContext>
{
    protected override bool Check(TypeContext context)
    {
        return context.NamedTypeSymbol.ContainingNamespace.ToDisplayString() == Name;
    }
}
