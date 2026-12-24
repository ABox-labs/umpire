using ABox.Umpire.App.Features.Compilations.Domain.Shared;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Rules.Descriptors;

public sealed class Denies(Selector target): RelationDescriptor(target)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP001",
        "Denied use",
        "{0} type '{1}' uses {2} type '{3}', and {4} denies {5}. Fix: remove the use of '{3}' from '{1}'.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    internal override IEnumerable<Diagnostic> Check(Rule rule, IReadOnlyList<TypeContext> typeContexts, TypeUses typeUses)
    {
        return Covered(rule, typeContexts, typeUses).Select(typeUse => Finding(rule, typeUse));
    }

    internal override bool Permits(TypeUse typeUse)
    {
        return false;
    }

    private Diagnostic Finding(Rule rule, TypeUse typeUse)
    {
        return Diagnostic.Create(diagnosticDescriptor, typeUse.Location, typeUse.Subject.ConceptName, typeUse.Subject.Name, typeUse.Used.ConceptName, typeUse.Used.Name, rule.Subject.Text, Target.Text);
    }
}
