using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.App.Plugins.Messages;

namespace Umpire.App.Features.Compilations.Slices.ReadCompilation;

public sealed record ReadCompilationRequest(string Project): Request<ProjectCompilation>;
