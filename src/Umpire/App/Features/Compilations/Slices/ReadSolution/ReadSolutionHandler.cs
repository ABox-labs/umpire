using ABox.Messages.Contracts;
using ABox.Messages.Handlers;
using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Infrastructure;
using Umpire.App.Plugins.Dotnet.Infrastructure;

namespace Umpire.App.Features.Compilations.Slices.ReadSolution;

public sealed class ReadSolutionHandler: Handler<ReadSolutionRequest, Solution>
{
    private readonly CompilerArguments compilerArguments = new(new DotnetCli());
    private readonly SolutionReader solutionReader = new();

    public override async Task<Result<Solution>> HandleAsync(IEnvelope<ReadSolutionRequest> envelope)
    {
        IReadOnlyList<ProjectArguments> projects = await compilerArguments.ReadAsync(envelope.Message.Folder, envelope.Message.BuildOptions, envelope.Cancellation);
        return solutionReader.Read(projects);
    }
}
