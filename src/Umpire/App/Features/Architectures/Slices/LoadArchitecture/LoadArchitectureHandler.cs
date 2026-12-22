using Microsoft.CodeAnalysis;
using Umpire.App.Features.Architectures.Domain.Shared;
using Umpire.App.Features.Architectures.Infrastructure;
using Umpire.App.Plugins.Messages;
using Umpire.Definition.Architectures;

namespace Umpire.App.Features.Architectures.Slices.LoadArchitecture;

public sealed class LoadArchitectureHandler: RequestHandler<LoadArchitectureRequest, Architecture>
{
    public override Task<Architecture> HandleAsync(LoadArchitectureRequest request, CancellationToken cancellationToken)
    {
        INamedTypeSymbol namedTypeSymbol = new ArchitectureFinder(request.Compilations).Find(request.Architecture);
        Architecture architecture = new ArchitectureLoader(request.Compilations).Load(namedTypeSymbol);
        return Task.FromResult(architecture);
    }
}
