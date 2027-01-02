namespace ABox.Umpire.Architectures.Findings.Lines;

internal sealed class ErrorLine(AppFolder appFolder): FindingLine
{
    public override int Order => 0;

    public override string? Label => null;

    public override string? Write(FindingContext context)
    {
        return $"error {context.Id} - {appFolder.Place(context.Location)}: {context.Message}";
    }
}
