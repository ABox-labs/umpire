using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Relations.Selectors;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class InheritsStep
{
    public static RelationEvaluator Inherits<TConcept>(this TypeRule typeRule) where TConcept : Concept
    {
        return typeRule.Then(new Inherits(typeRule.Subject, new OfConcept(typeof(TConcept))));
    }
}
