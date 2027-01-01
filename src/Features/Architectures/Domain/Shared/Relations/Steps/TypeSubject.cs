using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeSubject: Chain<TypeSubject>, ITypeSubject
{
    private readonly TypeRule typeRule;

    internal TypeSubject(TypeRule typeRule, Action<Operation, Type, FilterTrait?> append) : base(append)
    {
        this.typeRule = typeRule;
    }

    TypeRule ITypeSubject.TypeRule => typeRule;
}
