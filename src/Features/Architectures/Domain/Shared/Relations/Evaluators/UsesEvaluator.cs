
namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record UsesEvaluator(Relation Relation): RelationEvaluator(Relation)
{
    internal override bool Permits(TypeRelation typeRelation)
    {
        return !typeRelation.IsExposed;
    }
}
