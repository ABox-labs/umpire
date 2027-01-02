using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;

namespace AppData.Definition;

public sealed record IsInNamespaceEvaluator(string Name): Evaluator<TypeContext>
{
    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return context.NamedTypeSymbol.ContainingNamespace.ToDisplayString() == Name ? [context] : [];
    }
}
