using ABox.Messages.Contracts;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Compilations.ReadSolution;

public sealed record ReadSolutionRequest(string Folder, BuildOptions BuildOptions): IMessage<Solution>;
