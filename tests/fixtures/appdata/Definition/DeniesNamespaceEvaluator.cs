using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Walk;
using Microsoft.CodeAnalysis;

namespace AppData.Definition;

public sealed record DeniesNamespaceEvaluator(string Name): Evaluator<TypeContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "DATA001",
        "Denied namespace",
        "Type '{0}' uses the namespace '{1}'. Fix: remove the use of '{1}' from '{0}'.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return Uses(context).Any() ? [] : [context];
    }

    protected override IEnumerable<Diagnostic> Report(TypeContext context, IReadOnlyList<IRuleContext> matches, ResultTrait expected)
    {
        return Uses(context)
            .DistinctBy(location => location.GetLineSpan().StartLinePosition.Line)
            .Select(location => Diagnostic.Create(diagnosticDescriptor, location, context.Name, Name));
    }

    private IEnumerable<Location> Uses(TypeContext context)
    {
        IEnumerable<Location> usingLines = context.Get<UsingLines>().ByOwner[context.NamedTypeSymbol]
            .Where(usingLine => IsDenied(usingLine.Name))
            .Select(usingLine => usingLine.Location);
        IEnumerable<Location> typeUses = context.Get<TypeUses>().ByOwner[context.NamedTypeSymbol]
            .Where(typeUse => IsDenied(typeUse.Type.ContainingNamespace.ToDisplayString()))
            .SelectMany(typeUse => typeUse.Locations);
        return usingLines.Concat(typeUses);
    }

    private bool IsDenied(string name)
    {
        return name == Name || name.StartsWith(Name + ".", StringComparison.Ordinal);
    }
}
