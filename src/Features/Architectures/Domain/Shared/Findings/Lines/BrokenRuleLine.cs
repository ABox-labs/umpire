using ABox.Umpire.Architectures.Statements;

namespace ABox.Umpire.Architectures.Findings.Lines;

internal sealed class BrokenRuleLine: FindingLine
{
    private readonly StatementWriter statementWriter = new();

    public override int Order => 10;

    public override string? Write(FindingContext context)
    {
        return context.Rule is null ? null : statementWriter.Write(context.Rule.Origin)?.ToString();
    }
}
