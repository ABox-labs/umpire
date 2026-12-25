using ABox.Umpire.Architectures.Relations.Descriptors;
using ABox.Umpire.Architectures.Relations.Selectors;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class InheritsStep
{
    public static RelationDescriptor Inherits<TConcept>(this TypeRule typeRule) where TConcept : Concept
    {
        return typeRule.Then(new Inherits(typeRule.Subject, new Selector(typeof(TConcept))));
    }
}
