using System.Collections.Immutable;
using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Findings;

internal sealed class FindingWriter(IEnumerable<FindingLine> findingLines)
{
    public const string Lines = "Lines";

    private readonly FindingLine[] findingLines = findingLines.OrderBy(line => line.Label, StringComparer.Ordinal).ToArray();

    public Diagnostic Write(FindingContext context)
    {
        DiagnosticDescriptor diagnosticDescriptor = new(context.Id, English.Capitalize(English.Split(context.Id)), "{0}", "Architecture", DiagnosticSeverity.Error, isEnabledByDefault: true);
        string lines = string.Join('\n', Registered(context).Concat(context.Lines).Concat(context.Finding?.Lines ?? []).OrderBy(line => line.Order).Select(line => line.Text));
        return Diagnostic.Create(diagnosticDescriptor, context.Location, ImmutableDictionary<string, string?>.Empty.Add(Lines, lines), context.Message);
    }

    private IEnumerable<LineText> Registered(FindingContext context)
    {
        foreach(FindingLine line in findingLines)
        {
            if(line.Write(context) is string text)
            {
                yield return new LineText(line.Label is null ? text : $"{line.Label}: {text}", line.Order);
            }
        }
    }
}
