using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Relations.Selectors;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class ExposesStep
{
    public static RelationEvaluator Exposes<TConcept>(this TypeRule typeRule) where TConcept : Concept
    {
        return typeRule.Then(new Exposes(typeRule.Subject, new OfConcept(typeof(TConcept))));
    }
}
