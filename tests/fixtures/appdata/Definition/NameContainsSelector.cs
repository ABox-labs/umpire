using ABox.Umpire.Architectures.Relations;

namespace AppData.Definition;

public sealed record NameContainsSelector(string Fragment): Selector
{
    protected override string SentenceText => $"with '{Fragment}' in its name";

    protected override bool Check(TypeContext type, TypeContext subject)
    {
        return type.Name.Contains(Fragment, StringComparison.Ordinal);
    }
}
