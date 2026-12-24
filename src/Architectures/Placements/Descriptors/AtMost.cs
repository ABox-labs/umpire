using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements.Descriptors;

public sealed record AtMost(int Maximum): Descriptor<PlaceContext>(diagnosticDescriptor)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP008",
        "Place has too many",
        "{0} place '{1}' has {2} {0}, and {0} is AtMost({3}). Fix: keep at most {3} {0} in '{1}'.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override string Text => $"AtMost({Maximum})";

    public override bool Fits(PlaceContext context)
    {
        return context.Count <= Maximum;
    }

    public override IReadOnlyList<object> Details(PlaceContext context)
    {
        return [context.Count, Maximum];
    }
}
