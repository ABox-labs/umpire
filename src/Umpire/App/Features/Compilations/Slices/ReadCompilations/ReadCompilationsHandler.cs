using Microsoft.CodeAnalysis.CSharp;
using Umpire.App.Features.Compilations.Infrastructure;
using Umpire.App.Plugins.Messages;

namespace Umpire.App.Features.Compilations.Slices.ReadCompilations;

public sealed class ReadCompilationsHandler: RequestHandler<ReadCompilationsRequest, IReadOnlyList<CSharpCompilation>>
{
    private readonly ProjectList projectList;
    private readonly CompilerArguments compilerArguments;
    private readonly CompilationReader compilationReader = new();

    public ReadCompilationsHandler()
    {
        DotnetCli dotnetCli = new();
        projectList = new ProjectList(dotnetCli);
        compilerArguments = new CompilerArguments(dotnetCli);
    }

    public override async Task<IReadOnlyList<CSharpCompilation>> HandleAsync(ReadCompilationsRequest request, CancellationToken cancellationToken)
    {
        List<CSharpCompilation> compilations = new();
        foreach(string project in await projectList.ReadAsync(request.Path, cancellationToken))
        {
            compilations.Add(compilationReader.Read(await compilerArguments.ReadAsync(project, cancellationToken)));
        }
        return compilations;
    }
}
