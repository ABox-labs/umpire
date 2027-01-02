namespace ABox.Umpire.Architectures.Findings.Writers;

internal sealed class ErrorWriter(AppFolder appFolder): FindingWriter
{
    private readonly PartFindings partFindings = new();

    public override int Order => 0;

    public override void Write(Finding finding)
    {
        finding.Append($"error {finding.Id} - {appFolder.Place(finding.Location)}: {finding.Message}");
        partFindings.Write(finding);
    }
}
