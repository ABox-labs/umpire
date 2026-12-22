using System.Text.Json;
using Microsoft.CodeAnalysis;
using Umpire.App.Features.Validation.Domain.Shared;

namespace Umpire.App.Features.Validation.Infrastructure;

public sealed class SarifWriter
{
    public void Write(Report report, Stream stream)
    {
        using Utf8JsonWriter writer = new(stream, new JsonWriterOptions { Indented = true });
        writer.WriteStartObject();
        writer.WriteString("$schema", "https://json.schemastore.org/sarif-2.1.0.json");
        writer.WriteString("version", "2.1.0");
        writer.WriteStartArray("runs");
        writer.WriteStartObject();
        writer.WriteStartObject("tool");
        writer.WriteStartObject("driver");
        writer.WriteString("name", "Umpire");
        writer.WriteStartArray("rules");
        foreach(DiagnosticDescriptor diagnosticDescriptor in report.Diagnostics.Select(diagnostic => diagnostic.Descriptor).DistinctBy(descriptor => descriptor.Id).OrderBy(descriptor => descriptor.Id, StringComparer.Ordinal))
        {
            writer.WriteStartObject();
            writer.WriteString("id", diagnosticDescriptor.Id);
            writer.WriteStartObject("shortDescription");
            writer.WriteString("text", diagnosticDescriptor.Title.ToString());
            writer.WriteEndObject();
            writer.WriteEndObject();
        }
        writer.WriteEndArray();
        writer.WriteEndObject();
        writer.WriteEndObject();
        writer.WriteStartArray("results");
        foreach(Diagnostic diagnostic in report.Diagnostics)
        {
            WriteResult(writer, diagnostic);
        }
        writer.WriteEndArray();
        writer.WriteEndObject();
        writer.WriteEndArray();
        writer.WriteEndObject();
    }

    private void WriteResult(Utf8JsonWriter writer, Diagnostic diagnostic)
    {
        FileLinePositionSpan span = diagnostic.Location.GetLineSpan();
        writer.WriteStartObject();
        writer.WriteString("ruleId", diagnostic.Id);
        writer.WriteString("level", Level(diagnostic.Severity));
        writer.WriteStartObject("message");
        writer.WriteString("text", diagnostic.GetMessage());
        writer.WriteEndObject();
        writer.WriteStartArray("locations");
        writer.WriteStartObject();
        writer.WriteStartObject("physicalLocation");
        writer.WriteStartObject("artifactLocation");
        writer.WriteString("uri", Path.IsPathRooted(span.Path) ? new Uri(span.Path).AbsoluteUri : span.Path);
        writer.WriteEndObject();
        writer.WriteStartObject("region");
        writer.WriteNumber("startLine", span.StartLinePosition.Line + 1);
        writer.WriteNumber("startColumn", span.StartLinePosition.Character + 1);
        writer.WriteNumber("endLine", span.EndLinePosition.Line + 1);
        writer.WriteNumber("endColumn", span.EndLinePosition.Character + 1);
        writer.WriteEndObject();
        writer.WriteEndObject();
        writer.WriteEndObject();
        writer.WriteEndArray();
        writer.WriteEndObject();
    }

    private string Level(DiagnosticSeverity diagnosticSeverity)
    {
        return diagnosticSeverity switch
        {
            DiagnosticSeverity.Error => "error",
            DiagnosticSeverity.Warning => "warning",
            DiagnosticSeverity.Info => "note",
            _ => "none"
        };
    }
}
