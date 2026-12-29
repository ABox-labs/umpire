using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace AppData.Definition;

public sealed record DeniesNamespace(string Name): Evaluator<TypeContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "DATA001",
        "Denied namespace",
        "Type '{0}' uses the namespace '{1}'. Fix: remove the use of '{1}' from '{0}'.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override IEnumerable<Diagnostic> Check(TypeContext context)
    {
        IEnumerable<Location> usingLines = context.AppModel.UsingLines.Of(context.NamedTypeSymbol)
            .Where(usingLine => IsDenied(usingLine.Name))
            .Select(usingLine => usingLine.Location);
        IEnumerable<Location> typeUses = context.AppModel.TypeUses.From(context.NamedTypeSymbol)
            .Where(typeUse => IsDenied(typeUse.Type.ContainingNamespace.ToDisplayString()))
            .Select(typeUse => typeUse.Location);
        return usingLines.Concat(typeUses)
            .DistinctBy(location => location.GetLineSpan().StartLinePosition.Line)
            .Select(location => Diagnostic.Create(diagnosticDescriptor, location, context.Name, Name));
    }

    private bool IsDenied(string name)
    {
        return name == Name || name.StartsWith(Name + ".", StringComparison.Ordinal);
    }
}
