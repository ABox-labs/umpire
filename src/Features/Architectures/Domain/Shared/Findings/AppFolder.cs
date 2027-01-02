using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Findings;

internal sealed record AppFolder(string Path)
{
    public string Place(Location location)
    {
        FileLinePositionSpan span = location.GetMappedLineSpan();
        string path = System.IO.Path.GetRelativePath(Path, System.IO.Path.GetFullPath(span.Path, Path)).Replace('\\', '/');
        return $"{path}({span.StartLinePosition.Line + 1},{span.StartLinePosition.Character + 1})";
    }
}
