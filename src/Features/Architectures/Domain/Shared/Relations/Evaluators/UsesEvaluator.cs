using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record UsesEvaluator(Relation Relation, Count? Count = null): RelationEvaluator(Relation, Count)
{
    internal override bool Permits(TypeRelation typeRelation)
    {
        return !typeRelation.IsExposed;
    }
}
