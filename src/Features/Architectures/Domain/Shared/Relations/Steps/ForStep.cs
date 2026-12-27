using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class ForStep
{
    public static TypeSubject For<TConcept>(this RuleBook ruleBook, params Trait<TypeContext>[] traits) where TConcept : Concept, new()
    {
        Selection subject = new Selection().Add((concept, selectorTraits) => new OfConcept(concept, selectorTraits), typeof(TConcept), traits);
        return new TypeSubject(ruleBook.Add(new TypeRule(subject)), subject);
    }
}
