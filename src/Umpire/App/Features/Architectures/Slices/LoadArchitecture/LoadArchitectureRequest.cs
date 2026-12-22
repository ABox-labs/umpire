using Microsoft.CodeAnalysis.CSharp;
using Umpire.App.Plugins.Messages;
using Umpire.Definition.Architectures;

namespace Umpire.App.Features.Architectures.Slices.LoadArchitecture;

public sealed record LoadArchitectureRequest(IReadOnlyList<CSharpCompilation> Compilations): Request<Architecture>;
