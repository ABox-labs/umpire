namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record WithNamePrefixSelector(string Prefix): Selector
{
    protected override bool Check(TypeContext type, TypeContext subject)
    {
        return type.Name.StartsWith(Prefix, StringComparison.Ordinal);
    }
}
