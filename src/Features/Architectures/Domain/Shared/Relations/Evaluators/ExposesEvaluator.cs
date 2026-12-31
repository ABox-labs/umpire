using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record ExposesEvaluator(Relation Relation, ResultTrait? Result = null): RelationEvaluator(Relation, Result)
{
    private protected override bool Includes(TypeRelation typeRelation)
    {
        return true;
    }

    private protected override bool Counts(TypeRelation typeRelation)
    {
        return typeRelation.IsExposed;
    }
}
