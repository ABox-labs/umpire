using Microsoft.CodeAnalysis;
using Umpire.App.Plugins.Messages;
using Umpire.Definition.Architectures;

namespace Umpire.App.Features.Architectures.Slices.LoadArchitecture;

public sealed record LoadArchitectureRequest(IReadOnlyList<Compilation> Compilations, string Architecture): Request<Architecture>;
