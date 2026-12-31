using ABox.Umpire.Architectures.Relations;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine;

internal abstract class UseRule: EngineRule
{
    private static readonly DiagnosticDescriptor onlyUses = new(
        "UMP013",
        "Exposed use",
        "{0} type '{1}' exposes {2} type '{3}', and {0} can only use it. Fix: make the member less visible, or add an Exposes rule for {4}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private protected abstract DiagnosticDescriptor NotPermitted
    {
        get;
    }

    public sealed override IEnumerable<Diagnostic> Check(EngineContext context)
    {
        RelationEvaluator[] stated = context.Rules.Stated<TypeRule, RelationEvaluator>().Select(rule => rule.Evaluator).ToArray();
        Permissions permissions = new(stated, context.Options.DefaultPassedOnUse);
        return context.Types.SelectMany(type => type.Relations()
            .Where(use => Selects(use, stated.Any(evaluator => evaluator.Relation.Limits(use.Subject, use.Used))))
            .Where(use => !permissions.IsDenied(use.Subject, use.Used) && !permissions.Permits(use))
            .OnePerLine()
            .Select(line => Finding(line, permissions.Permits(line.Relation with { IsExposed = false }) ? onlyUses : NotPermitted)));
    }

    private protected abstract bool Selects(TypeRelation use, bool isCovered);

    private static Diagnostic Finding(RelationLine line, DiagnosticDescriptor diagnosticDescriptor)
    {
        TypeRelation use = line.Relation;
        return Diagnostic.Create(diagnosticDescriptor, line.Location, use.Subject.ConceptName, use.Subject.Name, use.Used.ConceptName, use.Used.Name, use.Subject.Place.Concept is null ? use.Subject.Name : use.Subject.ConceptName);
    }
}
