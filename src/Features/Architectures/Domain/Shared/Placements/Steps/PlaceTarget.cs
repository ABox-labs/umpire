using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Placements.Evaluators;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Steps;

public sealed class PlaceTarget: Chain<PlaceTarget, PlaceContext>
{
    private readonly PlaceRule placeRule;
    private Func<Has, Evaluator<PlaceContext>> join = has => has;
    private Has last;

    internal PlaceTarget(PlaceRule placeRule, Has has)
    {
        this.placeRule = placeRule;
        last = has;
        Update();
    }

    internal PlaceTarget With(ConnectionKind connectionKind, Type type)
    {
        last = last with { Named = [.. last.Named, new Named(connectionKind, type)] };
        return Update();
    }

    private protected override PlaceTarget Repeat(Operation operation, Type type, Trait<PlaceContext>? trait)
    {
        Evaluator<PlaceContext> before = placeRule.Evaluator!;
        join = has => before.Join(operation, has);
        last = new Has(type, trait);
        return Update();
    }

    private PlaceTarget Update()
    {
        placeRule.Evaluator = join(last);
        return this;
    }
}
