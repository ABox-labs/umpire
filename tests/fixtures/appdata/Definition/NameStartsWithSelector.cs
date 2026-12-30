using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Relations.Selectors;

namespace AppData.Definition;

public sealed record NameStartsWithSelector(string Prefix): Selector
{
    protected override bool Check(TypeContext type, TypeContext subject)
    {
        return type.Name.StartsWith(Prefix, StringComparison.Ordinal);
    }
}
