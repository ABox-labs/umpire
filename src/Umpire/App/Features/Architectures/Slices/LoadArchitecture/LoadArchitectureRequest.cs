using ABox.Messages.Contracts;
using ABox.Umpire.Definition.Architectures;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.App.Features.Architectures.Slices.LoadArchitecture;

public sealed record LoadArchitectureRequest(IReadOnlyList<Compilation> Compilations, string Architecture): IMessage<Architecture>;
