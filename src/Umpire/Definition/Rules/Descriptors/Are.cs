using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.Definition.Placements;
using Umpire.Definition.Traits;

namespace Umpire.Definition.Rules.Descriptors;

public sealed record Are(Selector Subject, Trait<TypeContext> Trait): Descriptor
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP005",
        "Wrong trait",
        "{0} type '{1}' does not fit {2}. Fix: change '{1}' to fit {2}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    internal override IEnumerable<Diagnostic> Check(ConceptMap conceptMap, TypeUses typeUses)
    {
        foreach(INamedTypeSymbol namedTypeSymbol in conceptMap.Types().Where(namedTypeSymbol => Subject.Matches(namedTypeSymbol, conceptMap) && !Trait.Fits(new TypeContext(namedTypeSymbol))))
        {
            yield return Diagnostic.Create(diagnosticDescriptor, namedTypeSymbol.Locations[0], conceptMap.ConceptOf(namedTypeSymbol)!.Name, namedTypeSymbol.Name, Trait.Text);
        }
    }
}
