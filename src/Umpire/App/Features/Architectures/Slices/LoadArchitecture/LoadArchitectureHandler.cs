using ABox.Messages.Contracts;
using ABox.Messages.Handlers;
using Microsoft.CodeAnalysis;
using Umpire.App.Features.Architectures.Domain.Shared;
using Umpire.App.Features.Architectures.Infrastructure;
using Umpire.Definition.Architectures;

namespace Umpire.App.Features.Architectures.Slices.LoadArchitecture;

public sealed class LoadArchitectureHandler: Handler<LoadArchitectureRequest, Architecture>
{
    public override Task<Result<Architecture>> HandleAsync(IEnvelope<LoadArchitectureRequest> envelope)
    {
        LoadArchitectureRequest request = envelope.Message;
        INamedTypeSymbol namedTypeSymbol = new ArchitectureFinder(request.Compilations).Find(request.Architecture);
        Architecture architecture = new ArchitectureLoader(request.Compilations).Load(namedTypeSymbol);
        return Task.FromResult<Result<Architecture>>(architecture);
    }
}
