using ABox.Umpire.App.Features.Compilations.Domain.Shared;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Rules;

internal sealed class RelationCheck(IReadOnlyList<Rule> rules)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP004",
        "Use with no rule",
        "{0} type '{1}' uses {2} type '{3}', and no rule covers it, and the relation default is Denied. Fix: add a Uses rule for {0}, or remove the use.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public IEnumerable<Diagnostic> Check(IReadOnlyList<TypeContext> typeContexts, TypeUses typeUses)
    {
        return typeContexts
            .SelectMany(typeUses.Of)
            .Where(IsUncovered)
            .Select(Finding);
    }

    private bool IsUncovered(TypeUse typeUse)
    {
        return typeUse.Used.Place.Concept != typeUse.Subject.Place.Concept && !rules.Any(rule => rule.Covers(typeUse));
    }

    private Diagnostic Finding(TypeUse typeUse)
    {
        return Diagnostic.Create(diagnosticDescriptor, typeUse.Location, typeUse.Subject.ConceptName, typeUse.Subject.Name, typeUse.Used.ConceptName, typeUse.Used.Name);
    }
}
