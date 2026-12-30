using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeSubject<TValue>: ITypeSubject, IChain<TypeSubject<TValue>, TValue>
{
    private readonly TypeRule typeRule;
    private readonly Action<Operation, TValue> append;

    internal TypeSubject(TypeRule typeRule, Action<Operation, TValue> append)
    {
        this.typeRule = typeRule;
        this.append = append;
    }

    TypeRule ITypeSubject.TypeRule => typeRule;

    Action<Operation, TValue> IChain<TypeSubject<TValue>, TValue>.Append => append;
}
