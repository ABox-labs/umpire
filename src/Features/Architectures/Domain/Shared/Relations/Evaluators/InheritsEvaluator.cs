
namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record InheritsEvaluator(Relation Relation): RelationEvaluator(Relation)
{
    internal override bool Permits(TypeRelation typeRelation)
    {
        return typeRelation.IsInherited;
    }
}
