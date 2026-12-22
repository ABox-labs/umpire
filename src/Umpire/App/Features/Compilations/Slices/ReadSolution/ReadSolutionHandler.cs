using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Infrastructure;
using Umpire.App.Plugins.Dotnet.Infrastructure;
using Umpire.App.Plugins.Messages;

namespace Umpire.App.Features.Compilations.Slices.ReadSolution;

public sealed class ReadSolutionHandler: RequestHandler<ReadSolutionRequest, Solution>
{
    private readonly CompilerArguments compilerArguments = new(new DotnetCli());
    private readonly SolutionReader solutionReader = new();

    public override async Task<Solution> HandleAsync(ReadSolutionRequest request, CancellationToken cancellationToken)
    {
        IReadOnlyList<ProjectArguments> projects = await compilerArguments.ReadAsync(request.Folder, request.BuildOptions, cancellationToken);
        return solutionReader.Read(projects);
    }
}
