using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class Target<TEvaluator, TContext>: Chain<Target<TEvaluator, TContext>> where TEvaluator : Evaluator<TContext> where TContext : IRuleContext
{
    internal Target(Rule<TContext> rule, Func<Type, FilterTrait?, TEvaluator> create)
        : base((operation, type, trait) => rule.Evaluator = rule.Evaluator!.Join(operation, create(type, trait)))
    {
    }
}
