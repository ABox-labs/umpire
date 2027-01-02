using ABox.Umpire.Architectures.Findings;

namespace AppData.Definition;

public sealed class DocsWriter: FindingWriter
{
    public override void Write(Finding finding)
    {
        finding.Append($"Docs: docs/rules.md#{finding.Id.ToLowerInvariant()}");
    }
}
