using ABox.Umpire.Architectures.Relations;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine.Rules;

internal sealed class AccessRule: UseRule
{
    private static readonly DiagnosticDescriptor onlyInherits = new(
        "UMP014",
        "Use outside the inheritance",
        "{0} type '{1}' uses {2} type '{3}', and {0} can only inherit it. Fix: remove the use of '{3}' from '{1}', or add a Uses rule for {4}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private protected override DiagnosticDescriptor NotPermitted => onlyInherits;

    private protected override bool Selects(TypeRelation use, bool isCovered)
    {
        return isCovered;
    }
}
