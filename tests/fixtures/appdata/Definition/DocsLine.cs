using ABox.Umpire.Architectures.Findings;

namespace AppData.Definition;

public sealed class DocsLine: GlobalLine
{
    public override string? Write(FindingContext context)
    {
        return context.Rule is null ? null : $"docs/rules.md#{context.Id.ToLowerInvariant()}";
    }
}
