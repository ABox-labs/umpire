using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Umpire.App.Plugins.Compilations.Domain;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules.Descriptors;

public sealed record Denies(Type Subject, Type Target): Descriptor(Subject)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP001",
        "Denied use",
        "{0} type '{1}' uses {2} type '{3}', and {0} denies {2}",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    internal override IEnumerable<Diagnostic> Check(ConceptMap conceptMap, CSharpCompilation compilation)
    {
        foreach(INamedTypeSymbol namedTypeSymbol in conceptMap.TypesOf(Subject))
        {
            foreach(Use use in UseWalk.Of(namedTypeSymbol, compilation).Where(use => conceptMap.ConceptOf(use.NamedTypeSymbol) == Target))
            {
                yield return Diagnostic.Create(diagnosticDescriptor, use.Location, Subject.Name, namedTypeSymbol.Name, Target.Name, use.NamedTypeSymbol.Name);
            }
        }
    }
}
