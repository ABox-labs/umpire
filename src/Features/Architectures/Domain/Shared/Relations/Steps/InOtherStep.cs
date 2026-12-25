using ABox.Umpire.Architectures.Relations.Selectors;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class InOtherStep
{
    public static RelationDescriptor InOther<TConcept>(this RelationDescriptor relationDescriptor) where TConcept : Concept
    {
        relationDescriptor.Target.Narrow(new InOther(typeof(TConcept)));
        return relationDescriptor;
    }
}
