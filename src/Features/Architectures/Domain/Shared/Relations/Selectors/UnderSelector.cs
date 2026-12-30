using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record UnderSelector(Type Type, Trait<TypeContext>? Trait): ConceptSelector(Type, Trait)
{
    protected override string Phrase => $"under {Type.Name}";

    protected override bool Matches(TypeContext type, TypeContext subject)
    {
        return new OfConceptSelector(Type, null).Selects(type, subject);
    }
}
