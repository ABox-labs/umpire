using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Relations.Selectors;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class DeniesStep
{
    public static RelationEvaluator Denies<TConcept>(this TypeRule typeRule) where TConcept : Concept
    {
        return typeRule.Then(new Denies(typeRule.Subject, new OfConcept(typeof(TConcept))));
    }
}
