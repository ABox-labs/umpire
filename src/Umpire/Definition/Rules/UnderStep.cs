using Umpire.Definition.Concepts;

namespace Umpire.Definition.Rules;

public static class UnderStep
{
    public static Rule Under<TConcept>(this Rule rule) where TConcept : Concept
    {
        rule.Subject.Under(typeof(TConcept));
        return rule;
    }

    public static RelationDescriptor Under<TConcept>(this RelationDescriptor relationDescriptor) where TConcept : Concept
    {
        relationDescriptor.Target.Under(typeof(TConcept));
        return relationDescriptor;
    }
}
