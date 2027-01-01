using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public record ExposesEvaluator(Relation Relation, ResultTrait? Result = null): RelationEvaluator(Relation, Result)
{
    protected override string Verb => "use";

    private protected override string PermittedVerb => "use and expose";

    private protected override bool Match(TypeRelation typeRelation)
    {
        return true;
    }
}
