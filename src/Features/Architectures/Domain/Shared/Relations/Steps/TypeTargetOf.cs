using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeTarget<TValue>: ITypeTarget, IChain<TypeTarget<TValue>, TValue>
{
    private readonly TypeRule typeRule;
    private readonly Action<Operation, TValue> append;

    internal TypeTarget(TypeRule typeRule, Action<Operation, TValue> append)
    {
        this.typeRule = typeRule;
        this.append = append;
    }

    TypeRule ITypeTarget.TypeRule => typeRule;

    Action<Operation, TValue> IChain<TypeTarget<TValue>, TValue>.Append => append;
}
