using ABox.Messages.Messages;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Compilations.ReadSolution;

public sealed record ReadSolutionRequest(string Folder, BuildOptions BuildOptions): Message<Solution>;
