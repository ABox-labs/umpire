using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public record ExposesEvaluator(Relation Relation, ResultTrait? Result = null): RelationEvaluator(Relation, Result)
{
    private protected override string Verb => Modal == "can" ? base.Verb : "use";

    private protected override bool Match(TypeRelation typeRelation)
    {
        return true;
    }
}
