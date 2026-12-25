using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements.Descriptors;

public sealed record One(): Descriptor<PlaceContext>(diagnosticDescriptor)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP007",
        "Place has more or less than one",
        "{0} place '{1}' has {2} {0}, and {0} is One. Fix: keep exactly one {0} in '{1}'.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override bool Fits(PlaceContext context)
    {
        return context.Count == 1;
    }

    public override IReadOnlyList<object> Details(PlaceContext context)
    {
        return [context.Count];
    }
}
