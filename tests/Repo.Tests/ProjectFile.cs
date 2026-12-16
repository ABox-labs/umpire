using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Repo.Tests;

internal sealed class ProjectFile(string path)
{
    public string Path { get; } = path;

    public string Name { get; } = System.IO.Path.GetFileNameWithoutExtension(path);

    public string Folder { get; } = RepoFiles.Relative(System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(path)) ?? RepoFiles.Root)[1..] + "/";

    public IReadOnlyList<string> References()
    {
        return XDocument.Load(Path)
            .Descendants("ProjectReference")
            .Select(reference => (string?)reference.Attribute("Include") ?? "")
            .Select(include => System.IO.Path.GetFileNameWithoutExtension(include.Replace('\\', '/')))
            .ToList();
    }

    public static IReadOnlyList<ProjectFile> All()
    {
        return RepoFiles.Find("src", "*.csproj")
            .Concat(RepoFiles.Find("tests", "*.csproj"))
            .Select(path => new ProjectFile(path))
            .ToList();
    }
}
