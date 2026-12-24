using ABox.Umpire.Architectures.Relations.Walk;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Descriptors;

internal sealed record Covered(IReadOnlyList<RelationDescriptor> RelationDescriptors, Verdict DefaultUse, Verdict DefaultPassedOnUse): Descriptor<TypeContext>(noRule)
{
    private static readonly DiagnosticDescriptor noRule = new(
        "UMP004",
        "Use with no rule",
        "{0} type '{1}' uses {2} type '{3}', and no rule covers it, and the default use is Denied. Fix: add a Uses or Exposes rule for {0}, or remove the use.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor onlyUses = new(
        "UMP013",
        "Exposed use",
        "{0} type '{1}' exposes {2} type '{3}', and {0} can only use it. Fix: make the member less visible, or add an Exposes rule for {0}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor onlyInherits = new(
        "UMP014",
        "Use outside the inheritance",
        "{0} type '{1}' uses {2} type '{3}', and {0} can only inherit it. Fix: remove the use of '{3}' from '{1}', or add a Uses rule for {0}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private readonly Permissions permissions = new(RelationDescriptors, DefaultPassedOnUse);

    public override bool Fits(TypeContext context)
    {
        return !Uncovered(context).Any();
    }

    public override IEnumerable<Diagnostic> Findings(TypeContext context)
    {
        return Uncovered(context).OnePerLine().Select(Finding);
    }

    private IEnumerable<TypeUse> Uncovered(TypeContext context)
    {
        return new TypeUses(context).Read()
            .Where(typeUse => IsLimited(typeUse) && !permissions.IsDenied(typeUse.Subject.Place, typeUse.Used.Place) && !permissions.Permits(typeUse));
    }

    private bool IsLimited(TypeUse typeUse)
    {
        return IsCovered(typeUse) || (DefaultUse == Verdict.Denied && typeUse.Used.Place.Concept != typeUse.Subject.Place.Concept);
    }

    private bool IsCovered(TypeUse typeUse)
    {
        return RelationDescriptors.Any(relationDescriptor => relationDescriptor.Covers(typeUse.Subject.Place, typeUse.Used.Place));
    }

    private Diagnostic Finding(TypeUse typeUse)
    {
        DiagnosticDescriptor diagnosticDescriptor = permissions.Permits(typeUse with { IsExposed = false }) ? onlyUses : IsCovered(typeUse) ? onlyInherits : noRule;
        return Diagnostic.Create(diagnosticDescriptor, typeUse.Location, typeUse.Subject.ConceptName, typeUse.Subject.Name, typeUse.Used.ConceptName, typeUse.Used.Name);
    }
}
