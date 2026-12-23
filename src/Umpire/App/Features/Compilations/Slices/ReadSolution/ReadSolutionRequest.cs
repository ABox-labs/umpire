using ABox.Messages.Contracts;
using ABox.Umpire.App.Features.Compilations.Domain.Shared;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.App.Features.Compilations.Slices.ReadSolution;

public sealed record ReadSolutionRequest(string Folder, BuildOptions BuildOptions): IMessage<Solution>;
