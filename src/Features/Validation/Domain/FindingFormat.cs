using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Validation;

internal sealed class FindingFormat(string folder)
{
    public IReadOnlyList<string> Write(Diagnostic diagnostic)
    {
        IEnumerable<string> lines = diagnostic.Properties
            .OrderBy(line => line.Key, StringComparer.Ordinal)
            .Select(line => $"{line.Key}: {line.Value}");
        return [$"{diagnostic.Severity.ToString().ToLowerInvariant()} {diagnostic.Id} - {Place(diagnostic.Location)}{diagnostic.GetMessage()}", .. lines];
    }

    private string Place(Location location)
    {
        if(location == Location.None)
        {
            return string.Empty;
        }
        FileLinePositionSpan span = location.GetMappedLineSpan();
        string path = Path.GetRelativePath(folder, Path.GetFullPath(span.Path, folder)).Replace('\\', '/');
        return $"{path}({span.StartLinePosition.Line + 1},{span.StartLinePosition.Character + 1}): ";
    }
}
