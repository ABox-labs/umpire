using System.Collections.Immutable;
using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Findings;

internal sealed class FindingWriter(IEnumerable<GlobalLine> globalLines)
{
    public const string Lines = "Lines";

    private readonly GlobalLine[] globalLines = globalLines.OrderBy(line => line.Order).ThenBy(line => line.Label, StringComparer.Ordinal).ToArray();

    public Diagnostic Write(FindingContext context)
    {
        DiagnosticDescriptor diagnosticDescriptor = new(context.Id, English.Capitalize(English.Split(context.Id)), "{0}", "Architecture", DiagnosticSeverity.Error, isEnabledByDefault: true);
        string lines = string.Join('\n', GlobalLines(context).Concat(context.Lines));
        return Diagnostic.Create(diagnosticDescriptor, context.Location, ImmutableDictionary<string, string?>.Empty.Add(Lines, lines), context.Message);
    }

    private IEnumerable<FindingLine> GlobalLines(FindingContext context)
    {
        foreach(GlobalLine line in globalLines)
        {
            if(line.Write(context) is string text)
            {
                yield return new FindingLine(line.Label, text);
            }
        }
    }
}
