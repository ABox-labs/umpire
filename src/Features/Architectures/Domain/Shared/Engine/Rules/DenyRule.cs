using ABox.Umpire.Architectures.Relations;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine.Rules;

internal sealed class DenyRule: AccessRule
{
    private static readonly DiagnosticDescriptor denied = new(
        "UMP001",
        "Denied use",
        "{0} type '{1}' {6} {2} type '{3}', and {4} denies {5}. Fix: remove the use of '{3}' from '{1}'.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private protected override IEnumerable<Diagnostic> Findings(TypeContext type, Permissions permissions)
    {
        return permissions.Denials(type).SelectMany(denial => type.Relations()
            .Where(denial.Denies)
            .OnePerLine()
            .Select(line => Finding(denied, line, denial.Relation.Subject.Text, denial.Relation.Target.Text, denial.Verb)));
    }
}
