using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Relations.Walk;

namespace ABox.Umpire.Architectures.Relations.Descriptors;

public sealed record Inherits(Selector Subject, Selector Target): RelationDescriptor(Subject, Target)
{
    internal override bool Permits(TypeUse typeUse)
    {
        return typeUse.IsInherited;
    }
}
