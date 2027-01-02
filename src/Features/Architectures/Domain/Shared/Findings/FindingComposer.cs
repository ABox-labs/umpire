using System.Collections.Immutable;
using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Findings;

internal sealed class FindingComposer(IEnumerable<FindingWriter> findingWriters)
{
    public const string Lines = "Lines";

    private readonly FindingWriter[] findingWriters = findingWriters.OrderBy(writer => writer.Order).ThenBy(writer => writer.GetType().Name, StringComparer.Ordinal).ToArray();

    public Diagnostic Compose(Finding finding)
    {
        foreach(FindingWriter writer in findingWriters)
        {
            finding.Position = writer.Order;
            writer.Write(finding);
        }
        DiagnosticDescriptor diagnosticDescriptor = new(finding.Id, English.Capitalize(English.Split(finding.Id)), "{0}", "Architecture", DiagnosticSeverity.Error, isEnabledByDefault: true);
        string lines = string.Join('\n', finding.Lines.OrderBy(line => line.Position).Select(line => line.Text));
        return Diagnostic.Create(diagnosticDescriptor, finding.Location, ImmutableDictionary<string, string?>.Empty.Add(Lines, lines), finding.Message);
    }
}
