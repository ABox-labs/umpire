namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record WithNameSuffixSelector(string Suffix): Selector
{
    protected override string Phrase => $"with name suffix '{Suffix}'";

    protected override bool Check(TypeContext type, TypeContext subject)
    {
        return type.Name.EndsWith(Suffix, StringComparison.Ordinal);
    }
}
