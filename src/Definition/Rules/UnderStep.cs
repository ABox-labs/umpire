using ABox.Umpire.Definition.Concepts;
using ABox.Umpire.Definition.Rules.Selectors;

namespace ABox.Umpire.Definition.Rules;

public static class UnderStep
{
    public static Rule Under<TConcept>(this Rule rule) where TConcept : Concept
    {
        rule.Subject.Narrow(new Under(typeof(TConcept)));
        return rule;
    }

    public static RelationDescriptor Under<TConcept>(this RelationDescriptor relationDescriptor) where TConcept : Concept
    {
        relationDescriptor.Target.Narrow(new Under(typeof(TConcept)));
        return relationDescriptor;
    }
}
