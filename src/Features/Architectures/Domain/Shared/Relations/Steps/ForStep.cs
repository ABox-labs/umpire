using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static partial class ForStep
{
    public static TypeSubject<ConceptSelector> For(this RuleBook ruleBook, Type type, Trait<TypeContext>? trait = null)
    {
        return new TypeSubject<ConceptSelector>(ruleBook.Add(new TypeRule(new OfSubjectSelector(type, trait))));
    }
}
