using ABox.Messages.Contracts;
using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain.Shared;

namespace Umpire.App.Features.Compilations.Slices.ReadSolution;

public sealed record ReadSolutionRequest(string Folder, BuildOptions BuildOptions): IMessage<Solution>;
