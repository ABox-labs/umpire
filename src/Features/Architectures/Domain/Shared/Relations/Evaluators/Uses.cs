using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Relations.Walk;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record Uses(Selector Subject, Selector Target): RelationEvaluator(Subject, Target)
{
    internal override bool Permits(TypeUse typeUse)
    {
        return !typeUse.IsExposed;
    }
}
