using Umpire.Definition.Concepts;
using Umpire.Definition.Rules.Descriptors;

namespace Umpire.Definition.Rules;

public static class DeniesStep
{
    public static RelationDescriptor Denies<TConcept>(this Rule rule) where TConcept : Concept
    {
        return rule.Then(new Denies(new Selector(typeof(TConcept))));
    }
}
