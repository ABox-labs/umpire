using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.App.Plugins.Messages;

namespace Umpire.App.Features.Compilations.Slices.ReadCompilations;

public sealed record ReadCompilationsRequest(string Path): Request<IReadOnlyList<ProjectCompilation>>;
