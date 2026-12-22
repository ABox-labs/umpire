using Umpire.Definition.Concepts;
using Umpire.Definition.Rules.Descriptors;

namespace Umpire.Definition.Rules;

public static class UsesStep
{
    public static RelationDescriptor Uses<TConcept>(this Rule rule) where TConcept : Concept
    {
        return rule.Then(new Uses(new Selector(typeof(TConcept))));
    }
}
