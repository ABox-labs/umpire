using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Umpire.App.Features.Compilations.Domain;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules.Descriptors;

public sealed record Fits(Type Subject, Placement Placement): Descriptor(Subject)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP003",
        "Placement trait",
        "{0} place does not fit {1}",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    internal override IEnumerable<Diagnostic> Check(ConceptMap conceptMap, TypeUses typeUses)
    {
        foreach(PlaceContext placeContext in conceptMap.PlacesOf(Placement).Where(placeContext => !Placement.Trait!.Fits(placeContext)))
        {
            yield return Diagnostic.Create(diagnosticDescriptor, Location.Create(placeContext.Folder, new TextSpan(), new LinePositionSpan()), Subject.Name, Placement.Trait!.Text);
        }
    }
}
