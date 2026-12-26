using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class ForStep
{
    public static TypeRule For<TConcept>(this RuleBook ruleBook) where TConcept : Concept
    {
        return ruleBook.Add(new TypeRule(new OfConcept(typeof(TConcept))));
    }
}
