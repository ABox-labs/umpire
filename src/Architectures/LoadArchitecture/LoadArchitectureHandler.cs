using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.LoadArchitecture;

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
