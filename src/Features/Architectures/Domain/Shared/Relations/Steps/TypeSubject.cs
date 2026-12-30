using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeSubject: Chain<TypeSubject, TypeContext>, ITypeSubject
{
    private readonly TypeRule typeRule;

    internal TypeSubject(TypeRule typeRule, Action<Operation, Type, Trait<TypeContext>?> append) : base(append)
    {
        this.typeRule = typeRule;
    }

    TypeRule ITypeSubject.TypeRule => typeRule;
}
