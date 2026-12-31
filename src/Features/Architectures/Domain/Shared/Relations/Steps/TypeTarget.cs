using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeTarget: Chain<TypeTarget>, ITypeTarget
{
    private readonly TypeRule typeRule;

    internal TypeTarget(TypeRule typeRule, Action<Operation, Type, FilterTrait?> append) : base(append)
    {
        this.typeRule = typeRule;
    }

    TypeRule ITypeTarget.TypeRule => typeRule;
}
