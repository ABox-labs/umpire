namespace ABox.Umpire.Architectures.Relations.Steps;

public static class InOtherStep
{
    public static RelationEvaluator InOther<TConcept>(this RelationEvaluator relationEvaluator) where TConcept : Concept
    {
        relationEvaluator.Cross(typeof(TConcept));
        return relationEvaluator;
    }
}
