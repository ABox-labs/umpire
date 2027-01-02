using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Symbols;

namespace AppData.Definition;

public sealed record WithAttributeSelector(Type Type, FilterTrait? Trait): TypeSelector(Type, Trait)
{
    protected override string SentenceText => $"marked with [{Type.Name.Replace(nameof(Attribute), string.Empty)}]";

    protected override void WriteFinding(Finding finding)
    {
        finding.Append($"The rule selects '{finding.Subject.Name}' by its attribute.", -10);
    }

    protected override bool Matches(TypeContext type, TypeContext subject)
    {
        return type.NamedTypeSymbol.GetAttributes().Any(attribute => attribute.AttributeClass?.Is(Type) == true);
    }
}
