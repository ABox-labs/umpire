using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class ForStep
{
    public static TypeSubject For<T>(this RuleBook ruleBook, Trait<TypeContext>? trait = null)
    {
        return ruleBook.For(typeof(T), trait);
    }

    public static TypeSubject For(this RuleBook ruleBook, Type type, Trait<TypeContext>? trait = null)
    {
        return new TypeSubject(ruleBook.Add(new TypeRule(new OfSubject(type, trait))));
    }
}
