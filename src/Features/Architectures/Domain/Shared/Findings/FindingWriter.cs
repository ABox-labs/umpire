using System.Collections.Immutable;
using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Findings;

internal sealed class FindingWriter(IEnumerable<FindingLine> lines)
{
    public Diagnostic Write(FindingContext context)
    {
        DiagnosticDescriptor diagnosticDescriptor = new(context.Id, English.Capitalize(English.Split(context.Id)), "{0}", "Architecture", DiagnosticSeverity.Error, isEnabledByDefault: true);
        return Diagnostic.Create(diagnosticDescriptor, context.Location, Lines(context), context.Message);
    }

    private ImmutableDictionary<string, string?> Lines(FindingContext context)
    {
        return lines
            .Select(line => KeyValuePair.Create(line.Label, line.Write(context)))
            .Where(line => !string.IsNullOrEmpty(line.Value))
            .GroupBy(line => line.Key)
            .ToImmutableDictionary(group => group.Key, group => (string?)string.Join(" ", group.Select(line => line.Value)));
    }
}
