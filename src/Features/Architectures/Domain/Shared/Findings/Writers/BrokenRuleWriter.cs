using ABox.Umpire.Architectures.Statements;

namespace ABox.Umpire.Architectures.Findings.Writers;

internal sealed class BrokenRuleWriter: FindingWriter
{
    private readonly StatementWriter statementWriter = new();

    public override int Order => 10;

    public override void Write(Finding finding)
    {
        if(finding.Rule is not null && statementWriter.Write(finding.Rule.Origin) is Statement statement)
        {
            finding.Append($"Broken Rule: {statement}");
        }
    }
}
