using ABox.Umpire.Architectures.Relations.Descriptors;
using ABox.Umpire.Architectures.Relations.Selectors;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class DeniesStep
{
    public static RelationDescriptor Denies<TConcept>(this TypeRule typeRule) where TConcept : Concept
    {
        return typeRule.Then(new Denies(typeRule.Subject, new Selector(typeof(TConcept))));
    }
}
