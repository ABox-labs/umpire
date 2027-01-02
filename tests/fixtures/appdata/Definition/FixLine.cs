using ABox.Umpire.Architectures.Findings;

namespace AppData.Definition;

public sealed class FixLine: FindingLine
{
    public override string? Write(FindingContext context)
    {
        return context.Id == "DeniesNamespace" ? "Move this code to a place that can use the namespace." : null;
    }
}
