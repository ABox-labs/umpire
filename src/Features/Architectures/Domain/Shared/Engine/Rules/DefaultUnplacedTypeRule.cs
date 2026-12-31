using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine.Rules;

internal sealed class DefaultUnplacedTypeRule: EngineRule
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP015",
        "Unplaced type",
        "Type '{0}' is not in a place, and the default for unplaced types is Denied. Fix: move '{0}' to a place, add a place for its folder, or make the place around it Open.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override bool Runs(ArchitectureOptions architectureOptions)
    {
        return architectureOptions.DefaultUnplacedType == Verdict.Denied;
    }

    public override IEnumerable<Diagnostic> Check(EngineContext context)
    {
        return context.Places
            .Where(place => place.Placement.Contents is null)
            .SelectMany(place => place.UnplacedTypes)
            .Select(type => Diagnostic.Create(diagnosticDescriptor, type.SourceLocation(), type.Name));
    }
}
