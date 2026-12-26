using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements.Evaluators;

public sealed record Open(): Evaluator<PlaceContext>
{
    public override IEnumerable<Diagnostic> Findings(PlaceContext context)
    {
        return [];
    }
}
