using Umpire.Definition.Concepts;

namespace Umpire.Definition.Rules;

public static class InOtherStep
{
    public static RelationDescriptor InOther<TConcept>(this RelationDescriptor relationDescriptor) where TConcept : Concept
    {
        relationDescriptor.Target.InOther(typeof(TConcept));
        return relationDescriptor;
    }
}
