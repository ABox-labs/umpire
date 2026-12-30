using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class ConnectionTarget: Chain<ConnectionTarget, PlaceContext>
{
    private readonly TypeRule typeRule;
    private readonly ConnectionEvaluator first;
    private Func<Type?, Evaluator<TypeContext>> evaluator;

    internal ConnectionTarget(TypeRule typeRule, ConnectionEvaluator first)
    {
        this.typeRule = typeRule;
        this.first = first;
        evaluator = same => first with { Same = same };
        typeRule.Evaluator = first;
    }

    public void InSame<T>() where T : Concept
    {
        typeRule.Evaluator = evaluator(typeof(T).RequireFolder());
    }

    private protected override ConnectionTarget Repeat(Operation operation, Type type, Trait<PlaceContext>? trait)
    {
        Func<Type?, Evaluator<TypeContext>> before = evaluator;
        evaluator = same => before(same).Join(operation, first with { Type = type, Trait = trait, Position = null, Same = same });
        typeRule.Evaluator = evaluator(null);
        return this;
    }
}
