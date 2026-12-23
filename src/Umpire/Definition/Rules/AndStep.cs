using ABox.Umpire.Definition.Concepts;

namespace ABox.Umpire.Definition.Rules;

public static class AndStep
{
    public static Rule And<TConcept>(this Rule rule) where TConcept : Concept
    {
        rule.Subject.Widen(typeof(TConcept));
        return rule;
    }

    public static RelationDescriptor And<TConcept>(this RelationDescriptor relationDescriptor) where TConcept : Concept
    {
        relationDescriptor.Target.Widen(typeof(TConcept));
        return relationDescriptor;
    }
}
