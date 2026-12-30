using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

internal sealed record CoveredEvaluator(IReadOnlyList<RelationEvaluator> RelationEvaluators, Verdict DefaultUse, Verdict DefaultPassedOnUse): Evaluator<TypeContext>
{
    private static readonly DiagnosticDescriptor noRule = new(
        "UMP004",
        "Use with no rule",
        "{0} type '{1}' uses {2} type '{3}', and no rule covers it, and the default use is Denied. Fix: add a Uses or Exposes rule for {4}, or remove the use.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor onlyUses = new(
        "UMP013",
        "Exposed use",
        "{0} type '{1}' exposes {2} type '{3}', and {0} can only use it. Fix: make the member less visible, or add an Exposes rule for {4}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor onlyInherits = new(
        "UMP014",
        "Use outside the inheritance",
        "{0} type '{1}' uses {2} type '{3}', and {0} can only inherit it. Fix: remove the use of '{3}' from '{1}', or add a Uses rule for {4}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private readonly Permissions permissions = new(RelationEvaluators, DefaultPassedOnUse);

    protected override IEnumerable<Diagnostic> Check(TypeContext context)
    {
        return Uncovered(context).OnePerLine().Select(Finding);
    }

    private IEnumerable<TypeRelation> Uncovered(TypeContext context)
    {
        return context.Relations()
            .Where(typeRelation => IsLimited(typeRelation) && !permissions.IsDenied(typeRelation.Subject, typeRelation.Used) && !permissions.Permits(typeRelation));
    }

    private bool IsLimited(TypeRelation typeRelation)
    {
        return IsCovered(typeRelation) || (DefaultUse == Verdict.Denied && typeRelation.Used.IsInRoot && typeRelation.Used.Place.Concept != typeRelation.Subject.Place.Concept);
    }

    private bool IsCovered(TypeRelation typeRelation)
    {
        return RelationEvaluators.Any(relationEvaluator => relationEvaluator.Relation.Limits(typeRelation.Subject, typeRelation.Used));
    }

    private Diagnostic Finding(RelationLine line)
    {
        TypeRelation typeRelation = line.Relation;
        DiagnosticDescriptor diagnosticDescriptor = permissions.Permits(typeRelation with { IsExposed = false }) ? onlyUses : IsCovered(typeRelation) ? onlyInherits : noRule;
        return Diagnostic.Create(diagnosticDescriptor, line.Location, typeRelation.Subject.ConceptName, typeRelation.Subject.Name, typeRelation.Used.ConceptName, typeRelation.Used.Name, typeRelation.Subject.Place.Concept is null ? typeRelation.Subject.Name : typeRelation.Subject.ConceptName);
    }
}
