using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static partial class ForStep
{
    public static TypeSubject For(this RuleBook ruleBook, Type type, Trait<TypeContext>? trait = null)
    {
        return new TypeSubject(ruleBook.Add(new TypeRule(new OfSubjectSelector(type, trait))), (other, limit) => new OfSubjectSelector(other, limit));
    }
}
