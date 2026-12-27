using ABox.Umpire.Architectures.Relations.Walk;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record Exposes(Relation Relation): RelationEvaluator(Relation)
{
    internal override bool Permits(TypeUse typeUse)
    {
        return true;
    }
}
