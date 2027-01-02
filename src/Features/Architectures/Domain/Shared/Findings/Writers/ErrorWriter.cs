namespace ABox.Umpire.Architectures.Findings.Writers;

internal sealed class ErrorWriter(AppFolder appFolder): FindingWriter
{
    public override int Order => 0;

    public override void Write(Finding finding)
    {
        finding.Append($"error {finding.Id} - {appFolder.Place(finding.Location)}: {finding.Message}");
        foreach(FindingSource source in finding.Sources.SelectMany(source => source.Part.Parts.Select(part => source with { Part = part })).Distinct())
        {
            source.Part.Write(finding, source.Context);
        }
    }
}
