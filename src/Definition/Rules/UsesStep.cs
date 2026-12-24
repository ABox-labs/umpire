using ABox.Umpire.Definition.Concepts;
using ABox.Umpire.Definition.Rules.Descriptors;

namespace ABox.Umpire.Definition.Rules;

public static class UsesStep
{
    public static RelationDescriptor Uses<TConcept>(this Rule rule) where TConcept : Concept
    {
        return rule.Then(new Uses(new Selector(typeof(TConcept))));
    }
}
