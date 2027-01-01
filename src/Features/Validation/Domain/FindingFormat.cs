using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Validation;

internal sealed class FindingFormat(string folder)
{
    public string Write(Diagnostic diagnostic)
    {
        string statement = diagnostic.Properties.GetValueOrDefault(Findings.Statement) is string text ? $"{text}: " : string.Empty;
        return $"{Place(diagnostic.Location)}{diagnostic.Severity.ToString().ToLowerInvariant()} {diagnostic.Id}: {statement}{diagnostic.GetMessage()}";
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
