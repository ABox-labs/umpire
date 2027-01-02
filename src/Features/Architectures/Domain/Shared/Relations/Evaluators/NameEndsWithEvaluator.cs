using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record NameEndsWithEvaluator(string Suffix): Evaluator<TypeContext>
{
    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return context.Name.EndsWith(Suffix, StringComparison.Ordinal) ? [context] : [];
    }
}
