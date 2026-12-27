using ABox.Umpire.Architectures.Placements.Traits;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements.Evaluators;

public sealed record Has(Type Type, IReadOnlyList<Trait<PlaceContext>> Traits): Evaluator<PlaceContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP017",
        "Wrong number of types",
        "{0} place '{1}' has {2} {3}, and {3} must be {4}. Fix: change the number of {3} in '{1}'.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override string Text => $"Has {Type.Name}";

    public override IEnumerable<Diagnostic> Findings(PlaceContext context)
    {
        PlaceContext contents = context with { Types = context.Types.Where(namedTypeSymbol => Selects(context.Placement, namedTypeSymbol)).ToArray() };
        return Counts()
            .Where(trait => !trait.Matches(contents))
            .Select(trait => Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, contents.Types.Count, Type.Name, trait));
    }

    internal bool Selects(Placement placement, INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.Is(Type) || placement.Resolves(Type, namedTypeSymbol);
    }

    private IReadOnlyList<Trait<PlaceContext>> Counts()
    {
        return Traits.Count == 0 ? [new Required()] : Traits;
    }
}
