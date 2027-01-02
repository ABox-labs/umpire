using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Findings;

public sealed record FindingContext
{
    internal FindingContext(Type source, Location location, string message)
    {
        Id = source.Word();
        Location = location;
        Message = message;
    }

    public string Id
    {
        get;
    }

    public Location Location
    {
        get;
    }

    public string Message
    {
        get;
    }

    public Rule? Rule
    {
        get; internal init;
    }

    public IReadOnlyList<FindingLine> Lines
    {
        get; internal init;
    } = [];

    public Finding? Finding
    {
        get; internal init;
    }
}
