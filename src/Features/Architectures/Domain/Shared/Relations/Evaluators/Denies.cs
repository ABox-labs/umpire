using ABox.Umpire.Architectures.Relations.Walk;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record Denies(Relation Relation): RelationEvaluator(Relation)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP001",
        "Denied use",
        "{0} type '{1}' uses {2} type '{3}', and {4} denies {5}. Fix: remove the use of '{3}' from '{1}'.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override IEnumerable<Diagnostic> Check(TypeContext context)
    {
        return Denied(context).OnePerLine().Select(Finding);
    }

    internal override bool Permits(TypeRelation typeRelation)
    {
        return false;
    }

    private protected override bool Meets(TypeContext context)
    {
        return !Denied(context).Any();
    }

    private IEnumerable<TypeRelation> Denied(TypeContext context)
    {
        return new TypeRelations(context).Read().Where(typeRelation => Relation.Covers(typeRelation.Subject, typeRelation.Used));
    }

    private Diagnostic Finding(TypeRelation typeRelation)
    {
        return Diagnostic.Create(diagnosticDescriptor, typeRelation.Location, typeRelation.Subject.ConceptName, typeRelation.Subject.Name, typeRelation.Used.ConceptName, typeRelation.Used.Name, Relation.Subject.Text, Relation.Target.Text);
    }
}
