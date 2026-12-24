using ABox.Messages.Contracts;
using ABox.Messages.Handlers;
using ABox.Umpire.App.Features.Architectures.Domain.Shared;
using ABox.Umpire.App.Features.Architectures.Infrastructure;
using ABox.Umpire.Definition.Architectures;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.App.Features.Architectures.Slices.LoadArchitecture;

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
