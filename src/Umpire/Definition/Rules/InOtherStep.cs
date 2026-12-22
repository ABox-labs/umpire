using Umpire.Definition.Concepts;
using Umpire.Definition.Rules.Selectors;

namespace Umpire.Definition.Rules;

public static class InOtherStep
{
    public static RelationDescriptor InOther<TConcept>(this RelationDescriptor relationDescriptor) where TConcept : Concept
    {
        relationDescriptor.Target.Narrow(new InOther(typeof(TConcept)));
        return relationDescriptor;
    }
}
