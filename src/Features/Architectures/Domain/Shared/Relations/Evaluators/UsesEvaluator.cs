using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record UsesEvaluator(Relation Relation, ResultTrait? Result = null): RelationEvaluator(Relation, Result)
{
    internal override bool Permits(TypeRelation typeRelation)
    {
        return !typeRelation.IsExposed;
    }
}
