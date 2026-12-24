using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Descriptors;

public sealed record Record(): Descriptor<TypeContext>(diagnosticDescriptor)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP011",
        "Type is not a record",
        "{0} type '{1}' is not a record, and {0} is Record. Fix: change '{1}' to a record.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override bool Fits(TypeContext context)
    {
        return context.NamedTypeSymbol.IsRecord;
    }
}
