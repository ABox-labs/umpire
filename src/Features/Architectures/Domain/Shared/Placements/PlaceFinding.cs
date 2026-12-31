using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

internal static class PlaceFinding
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP022",
        "Wrong place",
        "{0} place '{1}'{2} must be {3}. Fix: change the contents of '{1}' to make it {3}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static Diagnostic MustBe(this PlaceContext place, object setting, string details = "")
    {
        return Diagnostic.Create(diagnosticDescriptor, place.Location, place.ConceptName, place.Name, details, setting);
    }
}
