using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeTarget<TValue>: TypeTarget, IChain<TypeTarget<TValue>, TValue>
{
    private readonly Action<Operation, TValue> append;

    internal TypeTarget(TypeRule typeRule, Action<Operation, Type, Trait<TypeContext>?> appendType, Action<Operation, TValue> append) : base(typeRule, appendType)
    {
        this.append = append;
    }

    Action<Operation, TValue> IChain<TypeTarget<TValue>, TValue>.Append => append;
}
