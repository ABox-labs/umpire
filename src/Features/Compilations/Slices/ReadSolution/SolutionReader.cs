using ABox.Umpire.Plugins.Dotnet;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Compilations.ReadSolution;

internal sealed class SolutionReader
{
    private const string Analyzer = "/analyzer:";

    private readonly CompilerArguments compilerArguments = new(new DotnetCli());

    public async Task<Solution> ReadAsync(string folder, BuildOptions buildOptions, CancellationToken cancellationToken)
    {
        return Read(await compilerArguments.ReadAsync(folder, buildOptions, cancellationToken));
    }

    private Solution Read(IReadOnlyList<ProjectArguments> projects)
    {
        AdhocWorkspace adhocWorkspace = new();
        Dictionary<ProjectArguments, ProjectInfo> projectInfos = projects.ToDictionary(project => project, project => Info(project, projects, adhocWorkspace));
        IEnumerable<ProjectInfo> linkedProjectInfos = projects.Select(project => projectInfos[project].WithProjectReferences(Links(project, projectInfos)));
        return adhocWorkspace.AddSolution(SolutionInfo.Create(SolutionId.CreateNewId(), VersionStamp.Default, projects: linkedProjectInfos));
    }

    private ProjectInfo Info(ProjectArguments project, IReadOnlyList<ProjectArguments> projects, AdhocWorkspace adhocWorkspace)
    {
        IEnumerable<string> arguments = project.Arguments.Where(argument => !projects.Any(other => other.IsReference(argument)) && !IsMissingAnalyzer(argument));
        return CommandLineProject.CreateProjectInfo(Path.GetFileNameWithoutExtension(project.Project), LanguageNames.CSharp, arguments, Path.GetDirectoryName(project.Project)!, adhocWorkspace);
    }

    private IEnumerable<ProjectReference> Links(ProjectArguments project, Dictionary<ProjectArguments, ProjectInfo> projectInfos)
    {
        return projectInfos.Where(projectInfo => project.References(projectInfo.Key)).Select(projectInfo => new ProjectReference(projectInfo.Value.Id));
    }

    private bool IsMissingAnalyzer(string argument)
    {
        return argument.StartsWith(Analyzer, StringComparison.Ordinal) && !File.Exists(argument[Analyzer.Length..].Trim('"'));
    }
}
