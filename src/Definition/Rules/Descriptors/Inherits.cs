using ABox.Umpire.App.Features.Compilations.Domain.Shared;

namespace ABox.Umpire.Definition.Rules.Descriptors;

public sealed class Inherits(Selector target): RelationDescriptor(target)
{
    internal override bool Permits(TypeUse typeUse)
    {
        return typeUse.IsInherited;
    }
}
