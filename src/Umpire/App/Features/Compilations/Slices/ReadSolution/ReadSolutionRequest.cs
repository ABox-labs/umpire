using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.App.Plugins.Messages;

namespace Umpire.App.Features.Compilations.Slices.ReadSolution;

public sealed record ReadSolutionRequest(string Folder, BuildOptions BuildOptions): Request<Solution>;
