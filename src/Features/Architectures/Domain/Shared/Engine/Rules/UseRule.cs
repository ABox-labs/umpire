using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Walk.Traits;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine.Rules;

internal sealed class UseRule: EngineRule
{
    private static readonly DiagnosticDescriptor noRule = new(
        "UMP004",
        "Use with no rule",
        "{0} type '{1}' uses {2} type '{3}', and no rule and no default permits it. Fix: add a Uses or Exposes rule for {4}, or remove the use.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor onlyUses = new(
        "UMP013",
        "Exposed use",
        "{0} type '{1}' exposes {2} type '{3}', and {0} can only use it. Fix: make the member private, or add an Exposes rule for {4}.",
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

    public override IEnumerable<Diagnostic> Check(EngineContext context)
    {
        Permissions permissions = new(context.Rules.Of<TypeRule>().ToArray(), context.Options);
        return context.Types.SelectMany(type => Findings(type, permissions));
    }

    private static IEnumerable<Diagnostic> Findings(TypeContext type, Permissions permissions)
    {
        return type.Relations()
            .Where(use => !permissions.Permits(use) && !permissions.IsDenied(use))
            .OnePerLine()
            .Select(line => Finding(Reason(line.Relation, permissions), line));
    }

    private static Diagnostic Finding(DiagnosticDescriptor diagnosticDescriptor, RelationLine line)
    {
        (TypeContext subject, TypeContext used) = (line.Relation.Subject, line.Relation.Used);
        return Diagnostic.Create(diagnosticDescriptor, line.Location, subject.ConceptName, subject.Name, used.ConceptName, used.Name, subject.Place.Concept is null ? subject.Name : subject.ConceptName);
    }

    private static DiagnosticDescriptor Reason(TypeRelation use, Permissions permissions)
    {
        if(permissions.Permits(use with { Traits = [] }))
        {
            return onlyUses;
        }
        return permissions.Permits(use with { Traits = [new Inherited()] }) ? onlyInherits : noRule;
    }
}
