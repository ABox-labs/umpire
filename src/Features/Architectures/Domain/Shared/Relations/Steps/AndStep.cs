namespace ABox.Umpire.Architectures.Relations.Steps;

public static class AndStep
{
    public static TypeRule And<TConcept>(this TypeRule typeRule) where TConcept : Concept
    {
        typeRule.Subject.Widen(typeof(TConcept));
        return typeRule;
    }

    public static RelationDescriptor And<TConcept>(this RelationDescriptor relationDescriptor) where TConcept : Concept
    {
        relationDescriptor.Target.Widen(typeof(TConcept));
        return relationDescriptor;
    }
}
