using ABox.Umpire.Definition.Concepts;
using ABox.Umpire.Definition.Rules.Descriptors;

namespace ABox.Umpire.Definition.Rules;

public static class InheritsStep
{
    public static RelationDescriptor Inherits<TConcept>(this Rule rule) where TConcept : Concept
    {
        return rule.Then(new Inherits(new Selector(typeof(TConcept))));
    }
}
