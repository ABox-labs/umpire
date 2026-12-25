using ABox.Umpire.Architectures.Relations.Descriptors;
using ABox.Umpire.Architectures.Relations.Selectors;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class ExposesStep
{
    public static RelationDescriptor Exposes<TConcept>(this TypeRule typeRule) where TConcept : Concept
    {
        return typeRule.Then(new Exposes(typeRule.Subject, new Selector(typeof(TConcept))));
    }
}
