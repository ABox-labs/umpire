using ABox.Umpire.Definition.Concepts;
using ABox.Umpire.Definition.Rules.Descriptors;

namespace ABox.Umpire.Definition.Rules;

public static class DeniesStep
{
    public static RelationDescriptor Denies<TConcept>(this Rule rule) where TConcept : Concept
    {
        return rule.Then(new Denies(new Selector(typeof(TConcept))));
    }
}
