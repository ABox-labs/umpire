using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Relations.Selectors;

namespace AppData.Definition;

public sealed record WithAttributeSelector(Type Type, Trait? Trait): ConceptSelector(Type, Trait)
{
    protected override bool Matches(TypeContext type, TypeContext subject)
    {
        return type.NamedTypeSymbol.GetAttributes().Any(attribute => attribute.AttributeClass?.Is(Type) == true);
    }
}
