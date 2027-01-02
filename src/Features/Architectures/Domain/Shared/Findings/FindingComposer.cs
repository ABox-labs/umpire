using System.Collections.Immutable;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Sentences;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Findings;

internal sealed class FindingComposer(SentenceWriter sentenceWriter, IEnumerable<FindingWriter> findingWriters)
{
    public const string Lines = "Lines";

    private readonly FindingWriter[] findingWriters = findingWriters.OrderBy(writer => writer.Order).ThenBy(writer => writer.GetType().Name, StringComparer.Ordinal).ToArray();

    public Diagnostic Compose(Finding finding)
    {
        if(finding.Rule is Rule rule)
        {
            finding = finding with { Message = sentenceWriter.Write(rule, finding.Subject) + finding.Matches };
        }
        foreach(FindingWriter writer in findingWriters)
        {
            finding.Position = writer.Order;
            writer.Write(finding);
        }
        DiagnosticDescriptor diagnosticDescriptor = new(finding.Id, finding.Id, "{0}", "Architecture", DiagnosticSeverity.Error, isEnabledByDefault: true);
        string lines = string.Concat(finding.Lines.OrderBy(line => line.Position).Select(line => $"{(line.IsJoined ? ' ' : '\n')}{line.Text}")).TrimStart('\n');
        return Diagnostic.Create(diagnosticDescriptor, finding.Location, ImmutableDictionary<string, string?>.Empty.Add(Lines, lines), finding.Message);
    }
}
