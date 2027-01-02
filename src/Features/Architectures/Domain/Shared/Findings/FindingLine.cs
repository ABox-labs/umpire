namespace ABox.Umpire.Architectures.Findings;

public sealed record FindingLine(string Label, string Text)
{
    public override string ToString()
    {
        return $"{Label}: {Text}";
    }
}
