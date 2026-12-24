using ABox.Umpire.App.Features.Compilations.Domain.Shared;
using ABox.Umpire.Definition.Architectures;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Rules;

internal sealed class RelationCheck(IReadOnlyList<Rule> rules, ArchitectureOptions architectureOptions)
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

    public IEnumerable<Diagnostic> Check(IReadOnlyList<TypeContext> typeContexts, TypeUses typeUses)
    {
        Permissions permissions = new(rules, typeContexts.Select(typeContext => typeContext.Place).Distinct().ToArray(), architectureOptions.DefaultPassedOnUse);
        return typeContexts
            .SelectMany(typeUses.Of)
            .Where(typeUse => IsLimited(typeUse) && !permissions.IsDenied(typeUse.Subject.Place, typeUse.Used.Place) && !permissions.Permits(typeUse))
            .OnePerLine()
            .Select(typeUse => Finding(permissions, typeUse));
    }

    private bool IsLimited(TypeUse typeUse)
    {
        return IsCovered(typeUse) || (architectureOptions.DefaultUse == Verdict.Denied && typeUse.Used.Place.Concept != typeUse.Subject.Place.Concept);
    }

    private bool IsCovered(TypeUse typeUse)
    {
        return rules.Any(rule => rule.Covers(typeUse.Subject.Place, typeUse.Used.Place));
    }

    private Diagnostic Finding(Permissions permissions, TypeUse typeUse)
    {
        DiagnosticDescriptor diagnosticDescriptor = permissions.Permits(typeUse with { IsExposed = false }) ? onlyUses : IsCovered(typeUse) ? onlyInherits : noRule;
        return Diagnostic.Create(diagnosticDescriptor, typeUse.Location, typeUse.Subject.ConceptName, typeUse.Subject.Name, typeUse.Used.ConceptName, typeUse.Used.Name);
    }
}
