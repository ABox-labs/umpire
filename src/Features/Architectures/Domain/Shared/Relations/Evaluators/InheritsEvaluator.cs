using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record InheritsEvaluator(Relation Relation, ResultTrait? Result = null): RelationEvaluator(Relation, Result)
{
    private protected override bool Includes(TypeRelation typeRelation)
    {
        return typeRelation.IsInherited;
    }

    private protected override bool Counts(TypeRelation typeRelation)
    {
        return typeRelation.IsInherited;
    }
}
