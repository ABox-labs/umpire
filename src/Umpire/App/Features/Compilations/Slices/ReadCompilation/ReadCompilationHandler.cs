using Microsoft.CodeAnalysis.CSharp;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.App.Features.Compilations.Infrastructure;
using Umpire.App.Plugins.Messages;

namespace Umpire.App.Features.Compilations.Slices.ReadCompilation;

public sealed class ReadCompilationHandler: RequestHandler<ReadCompilationRequest, ProjectCompilation>
{
    private readonly CompilerArguments compilerArguments = new();
    private readonly CompilationReader compilationReader = new();

    public override async Task<ProjectCompilation> HandleAsync(ReadCompilationRequest request, CancellationToken cancellationToken)
    {
        CSharpCommandLineArguments arguments = await compilerArguments.ReadAsync(request.Project, cancellationToken);
        return new ProjectCompilation(compilationReader.Read(arguments), arguments.BaseDirectory!);
    }
}
