using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal sealed record OfSubjectSelector(Type Type, Trait<TypeContext>? Trait): OfConceptSelector(Type, Trait)
{
    private protected override bool Contains(TypeContext type)
    {
        return Type.IsSubclassOf(typeof(ConceptBase)) ? type.Reach.Contains(Type) : Member.Matches(type);
    }
}
