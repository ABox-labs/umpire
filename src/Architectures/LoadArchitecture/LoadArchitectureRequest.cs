using ABox.Messages.Messages;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.LoadArchitecture;

public sealed record LoadArchitectureRequest(IReadOnlyList<Compilation> Compilations, string Architecture): Message<Architecture>;
