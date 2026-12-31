using ABox.Umpire.Architectures.Relations;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine.Rules;

internal sealed class UseRule: AccessRule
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

    private protected override IEnumerable<Diagnostic> Findings(TypeContext type, Permissions permissions)
    {
        return type.Relations()
            .Where(use => !permissions.Permits(use) && !permissions.IsDenied(use))
            .OnePerLine()
            .Select(line => Finding(Reason(line.Relation, permissions), line, type.Place.Concept is null ? type.Name : type.ConceptName));
    }

    private static DiagnosticDescriptor Reason(TypeRelation use, Permissions permissions)
    {
        if(permissions.Permits(use with { IsExposed = false }))
        {
            return onlyUses;
        }
        return permissions.Permits(use with { IsExposed = false, IsInherited = true }) ? onlyInherits : noRule;
    }
}
