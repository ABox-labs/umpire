using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Walk;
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
        IEnumerable<Location> usingLines = context.AppModel.Get(new UsingLinesQuery()).ByOwner[context.NamedTypeSymbol]
            .Where(usingLine => IsDenied(usingLine.Name))
            .Select(usingLine => usingLine.Location);
        IEnumerable<Location> typeUses = context.AppModel.Get(new TypeUsesQuery()).ByOwner[context.NamedTypeSymbol]
            .Where(typeUse => IsDenied(typeUse.Type.ContainingNamespace.ToDisplayString()))
            .SelectMany(typeUse => typeUse.Locations);
        return usingLines.Concat(typeUses)
            .DistinctBy(location => location.GetLineSpan().StartLinePosition.Line)
            .Select(location => Diagnostic.Create(diagnosticDescriptor, location, context.Name, Name));
    }

    private bool IsDenied(string name)
    {
        return name == Name || name.StartsWith(Name + ".", StringComparison.Ordinal);
    }
}
