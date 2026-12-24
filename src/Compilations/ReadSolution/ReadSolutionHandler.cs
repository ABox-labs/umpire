using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Umpire.Plugins.Dotnet;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Compilations.ReadSolution;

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
