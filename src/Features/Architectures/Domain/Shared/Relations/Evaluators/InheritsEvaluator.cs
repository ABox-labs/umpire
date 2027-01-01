using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Walk.Traits;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record InheritsEvaluator(Relation Relation, ResultTrait? Result = null): RelationEvaluator(Relation, Result)
{
    private protected override bool Match(TypeRelation typeRelation)
    {
        return typeRelation.Has<Inherited>();
    }
}
