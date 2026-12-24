using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Relations.Walk;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Descriptors;

public sealed record Denies(Selector Subject, Selector Target): RelationDescriptor(Subject, Target, diagnosticDescriptor)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP001",
        "Denied use",
        "{0} type '{1}' uses {2} type '{3}', and {4} denies {5}. Fix: remove the use of '{3}' from '{1}'.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override bool Fits(TypeContext context)
    {
        return !Denied(context).Any();
    }

    public override IEnumerable<Diagnostic> Findings(TypeContext context)
    {
        return Denied(context).OnePerLine().Select(Finding);
    }

    internal override bool Permits(TypeUse typeUse)
    {
        return false;
    }

    private IEnumerable<TypeUse> Denied(TypeContext context)
    {
        return new TypeUses(context).Read().Where(typeUse => Covers(typeUse.Subject.Place, typeUse.Used.Place));
    }

    private Diagnostic Finding(TypeUse typeUse)
    {
        return Diagnostic.Create(diagnosticDescriptor, typeUse.Location, typeUse.Subject.ConceptName, typeUse.Subject.Name, typeUse.Used.ConceptName, typeUse.Used.Name, Subject.Text, Target.Text);
    }
}
