using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record NameStartsWithEvaluator(string Prefix): Evaluator<TypeContext>
{
    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return context.Name.StartsWith(Prefix, StringComparison.Ordinal) ? [context] : [];
    }
}
