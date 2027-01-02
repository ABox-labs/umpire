using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Findings;

public abstract class FindingLine
{
    private const string Suffix = "Line";

    internal string Label => English.Title(GetType().Name.EndsWith(Suffix, StringComparison.Ordinal) ? GetType().Name[..^Suffix.Length] : GetType().Name);

    public abstract string? Write(FindingContext context);
}
