using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeSubject<TValue>: TypeSubject, IChain<TypeSubject<TValue>, TValue>
{
    private readonly Action<Operation, TValue> append;

    internal TypeSubject(TypeRule typeRule, Action<Operation, Type, Trait<TypeContext>?> appendType, Action<Operation, TValue> append) : base(typeRule, appendType)
    {
        this.append = append;
    }

    Action<Operation, TValue> IChain<TypeSubject<TValue>, TValue>.Append => append;
}
