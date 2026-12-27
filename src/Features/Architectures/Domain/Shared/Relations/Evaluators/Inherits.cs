using ABox.Umpire.Architectures.Relations.Walk;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record Inherits(Relation Relation): RelationEvaluator(Relation)
{
    internal override bool Permits(TypeUse typeUse)
    {
        return typeUse.IsInherited;
    }
}
