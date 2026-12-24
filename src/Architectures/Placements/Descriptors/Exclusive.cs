using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements.Descriptors;

public sealed record Exclusive(): Descriptor<PlaceContext>(diagnosticDescriptor)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP009",
        "Exclusive place has other types",
        "{0} place '{1}' has types outside its places: {2}, and {0} is Exclusive. Fix: move them to a place of '{1}'.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override bool Fits(PlaceContext context)
    {
        return context.Strangers.Count == 0;
    }

    public override IReadOnlyList<object> Details(PlaceContext context)
    {
        return [string.Join(", ", context.Strangers.Select(stranger => stranger.Name))];
    }
}
