using ABox.Umpire.Architectures.Relations.Descriptors;
using ABox.Umpire.Architectures.Relations.Selectors;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class UsesStep
{
    public static RelationDescriptor Uses<TConcept>(this TypeRule typeRule) where TConcept : Concept
    {
        return typeRule.Then(new Uses(typeRule.Subject, new Selector(typeof(TConcept))));
    }
}
