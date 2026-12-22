using Microsoft.CodeAnalysis.CSharp;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.App.Features.Compilations.Infrastructure;
using Umpire.App.Features.Compilations.Infrastructure.Generators;
using Umpire.App.Plugins.Messages;

namespace Umpire.App.Features.Compilations.Slices.ReadCompilations;

public sealed class ReadCompilationsHandler: RequestHandler<ReadCompilationsRequest, IReadOnlyList<ProjectCompilation>>
{
    private readonly ProjectList projectList;
    private readonly CompilerArguments compilerArguments;
    private readonly CompilationReader compilationReader = new();
    private readonly SourceGeneration sourceGeneration = new();

    public ReadCompilationsHandler()
    {
        DotnetCli dotnetCli = new();
        projectList = new ProjectList(dotnetCli);
        compilerArguments = new CompilerArguments(dotnetCli);
    }

    public override async Task<IReadOnlyList<ProjectCompilation>> HandleAsync(ReadCompilationsRequest request, CancellationToken cancellationToken)
    {
        List<ProjectCompilation> projectCompilations = new();
        foreach(string project in await projectList.ReadAsync(request.Path, cancellationToken))
        {
            CSharpCommandLineArguments arguments = await compilerArguments.ReadAsync(project, cancellationToken);
            CSharpCompilation compilation = compilationReader.Read(arguments);
            CSharpCompilation generatedCompilation = sourceGeneration.Run(compilation, arguments);
            projectCompilations.Add(new ProjectCompilation(generatedCompilation, generatedCompilation.SyntaxTrees.Except(compilation.SyntaxTrees).ToArray()));
        }
        return projectCompilations;
    }
}
