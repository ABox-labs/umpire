using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace AppData.Definition;

public sealed record IsInNamespaceEvaluator(string Name): Evaluator<TypeContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "DATA003",
        "Wrong namespace",
        "Type '{0}' is not in the namespace '{1}'. Fix: move '{0}' to '{1}'.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return context.NamedTypeSymbol.ContainingNamespace.ToDisplayString() == Name ? [context] : [];
    }

    protected override IEnumerable<Diagnostic> Report(TypeContext context, IReadOnlyList<IRuleContext> matches, ResultTrait expected)
    {
        return [Diagnostic.Create(diagnosticDescriptor, context.Location, context.Name, Name)];
    }
}
