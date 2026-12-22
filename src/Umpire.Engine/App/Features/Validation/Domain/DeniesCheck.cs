using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Umpire.Definition.Rules;

namespace Umpire.Engine.App.Features.Validation.Domain;

internal static class DeniesCheck
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new DiagnosticDescriptor(
        "UMP001",
        "Denied use",
        "{0} type '{1}' uses {2} type '{3}', and {0} denies {2}",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static IEnumerable<Diagnostic> Run(Denies denies, ConceptMap conceptMap, CSharpCompilation compilation)
    {
        foreach (INamedTypeSymbol namedTypeSymbol in conceptMap.TypesOf(denies.Subject))
        {
            foreach (Use use in UseWalk.Of(namedTypeSymbol, compilation).Where(use => conceptMap.ConceptOf(use.NamedTypeSymbol) == denies.Target))
            {
                yield return Diagnostic.Create(diagnosticDescriptor, use.Location, denies.Subject.Name, namedTypeSymbol.Name, denies.Target.Name, use.NamedTypeSymbol.Name);
            }
        }
    }
}
