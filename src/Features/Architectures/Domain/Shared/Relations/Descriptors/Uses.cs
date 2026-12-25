using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Relations.Walk;

namespace ABox.Umpire.Architectures.Relations.Descriptors;

public sealed record Uses(Selector Subject, Selector Target): RelationDescriptor(Subject, Target)
{
    internal override bool Permits(TypeUse typeUse)
    {
        return !typeUse.IsExposed;
    }
}
