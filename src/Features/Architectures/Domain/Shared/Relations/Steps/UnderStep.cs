using ABox.Umpire.Architectures.Relations.Selectors;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class UnderStep
{
    public static TypeRule Under<TConcept>(this TypeRule typeRule) where TConcept : Concept
    {
        typeRule.Subject = new Under(typeRule.Subject, typeof(TConcept));
        return typeRule;
    }

    public static RelationEvaluator Under<TConcept>(this RelationEvaluator relationEvaluator) where TConcept : Concept
    {
        relationEvaluator.Target = new Under(relationEvaluator.Target, typeof(TConcept));
        return relationEvaluator;
    }
}
