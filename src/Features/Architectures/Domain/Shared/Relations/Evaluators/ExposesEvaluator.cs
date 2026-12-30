
namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record ExposesEvaluator(Relation Relation): RelationEvaluator(Relation)
{
    internal override bool Permits(TypeRelation typeRelation)
    {
        return true;
    }
}
