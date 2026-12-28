using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeTraits: TraitChain<TypeTraits, TypeContext>
{
    internal TypeTraits(TypeRule typeRule, Func<Trait<TypeContext>, Evaluator<TypeContext>> create, Trait<TypeContext> trait) : base(typeRule, create, trait)
    {
    }
}
