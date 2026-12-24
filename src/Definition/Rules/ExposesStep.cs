using ABox.Umpire.Definition.Concepts;
using ABox.Umpire.Definition.Rules.Descriptors;

namespace ABox.Umpire.Definition.Rules;

public static class ExposesStep
{
    public static RelationDescriptor Exposes<TConcept>(this Rule rule) where TConcept : Concept
    {
        return rule.Then(new Exposes(new Selector(typeof(TConcept))));
    }
}
