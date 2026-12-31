using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Symbols;

namespace AppData.Definition;

public sealed record WithAttributeSelector(Type Type, FilterTrait? Trait): TypeSelector(Type, Trait)
{
    protected override bool Matches(TypeContext type, TypeContext subject)
    {
        return type.NamedTypeSymbol.GetAttributes().Any(attribute => attribute.AttributeClass?.Is(Type) == true);
    }
}
