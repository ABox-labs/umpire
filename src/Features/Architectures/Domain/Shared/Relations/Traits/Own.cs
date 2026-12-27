using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Traits;

public sealed record Own: Trait<TypeContext>
{
    protected override bool Check(TypeContext context)
    {
        return true;
    }
}
