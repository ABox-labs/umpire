using Umpire.Definition.Concepts;

namespace Umpire.Definition.Rules;

public static class AndStep
{
    public static Rule And<TConcept>(this Rule rule) where TConcept : Concept
    {
        rule.Subject.Add(typeof(TConcept));
        return rule;
    }

    public static RelationDescriptor And<TConcept>(this RelationDescriptor relationDescriptor) where TConcept : Concept
    {
        relationDescriptor.Target.Add(typeof(TConcept));
        return relationDescriptor;
    }
}
