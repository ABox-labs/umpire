using ABox.Umpire.Architectures.Relations.Selectors;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class UnderStep
{
    public static TypeRule Under<TConcept>(this TypeRule typeRule) where TConcept : Concept
    {
        typeRule.Subject.Narrow(new Under(typeof(TConcept)));
        return typeRule;
    }

    public static RelationDescriptor Under<TConcept>(this RelationDescriptor relationDescriptor) where TConcept : Concept
    {
        relationDescriptor.Target.Narrow(new Under(typeof(TConcept)));
        return relationDescriptor;
    }
}
