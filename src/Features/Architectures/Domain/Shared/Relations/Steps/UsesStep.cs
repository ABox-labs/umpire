using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Relations.Selectors;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class UsesStep
{
    public static RelationEvaluator Uses<TConcept>(this TypeRule typeRule) where TConcept : Concept
    {
        return typeRule.Then(new Uses(typeRule.Subject, new OfConcept(typeof(TConcept))));
    }
}
