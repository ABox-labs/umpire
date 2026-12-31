using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine.Rules;

internal sealed class UncoveredUseRule: UseRule
{
    private static readonly DiagnosticDescriptor noRule = new(
        "UMP004",
        "Use with no rule",
        "{0} type '{1}' uses {2} type '{3}', and no rule covers it, and the default use is Denied. Fix: add a Uses or Exposes rule for {4}, or remove the use.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private protected override DiagnosticDescriptor NotPermitted => noRule;

    public override bool Runs(ArchitectureOptions architectureOptions)
    {
        return architectureOptions.DefaultUse == Verdict.Denied;
    }

    private protected override bool Selects(TypeRelation use, bool isCovered)
    {
        return !isCovered && use.Used.IsInRoot && use.Used.Place.Concept != use.Subject.Place.Concept;
    }
}
