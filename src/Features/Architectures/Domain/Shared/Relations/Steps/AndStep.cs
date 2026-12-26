using ABox.Umpire.Architectures.Relations.Selectors;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class AndStep
{
    public static TypeRule And<TConcept>(this TypeRule typeRule) where TConcept : Concept
    {
        typeRule.Subject = typeRule.Subject.And(new OfConcept(typeof(TConcept)));
        return typeRule;
    }

    public static RelationEvaluator And<TConcept>(this RelationEvaluator relationEvaluator) where TConcept : Concept
    {
        relationEvaluator.Target = relationEvaluator.Target.And(new OfConcept(typeof(TConcept)));
        return relationEvaluator;
    }
}
