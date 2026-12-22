using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules.Descriptors;

public sealed record EndsWith(Type Subject, string Suffix): Descriptor(Subject)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP002",
        "Wrong name suffix",
        "{0} type '{1}' has a name that does not end with '{2}'",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    internal override IEnumerable<Diagnostic> Check(ConceptMap conceptMap, TypeUses typeUses)
    {
        foreach(INamedTypeSymbol namedTypeSymbol in conceptMap.TypesOf(Subject).Where(type => !type.Name.EndsWith(Suffix, StringComparison.Ordinal)))
        {
            yield return Diagnostic.Create(diagnosticDescriptor, namedTypeSymbol.Locations[0], Subject.Name, namedTypeSymbol.Name, Suffix);
        }
    }
}
