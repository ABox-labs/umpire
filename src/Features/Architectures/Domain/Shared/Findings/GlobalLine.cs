using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Findings;

public abstract class GlobalLine
{
    private const string Suffix = "Line";

    public virtual int Order => 100;

    internal string Label => English.Title(GetType().Name.EndsWith(Suffix, StringComparison.Ordinal) ? GetType().Name[..^Suffix.Length] : GetType().Name);

    public abstract string? Write(FindingContext context);
}
