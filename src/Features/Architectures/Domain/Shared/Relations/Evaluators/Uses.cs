using ABox.Umpire.Architectures.Relations.Walk;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record Uses(Relation Relation): RelationEvaluator(Relation)
{
    internal override bool Permits(TypeRelation typeRelation)
    {
        return !typeRelation.IsExposed;
    }
}
