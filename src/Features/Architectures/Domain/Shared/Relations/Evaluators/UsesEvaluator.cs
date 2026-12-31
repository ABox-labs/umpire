using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public record UsesEvaluator(Relation Relation, ResultTrait? Result = null): RelationEvaluator(Relation, Result)
{
    internal override string Verb => "uses";

    private protected override bool Includes(TypeRelation typeRelation)
    {
        return !typeRelation.IsExposed;
    }
}
