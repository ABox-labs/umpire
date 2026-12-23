using ABox.Messages.Contracts;
using Microsoft.CodeAnalysis;
using Umpire.Definition.Architectures;

namespace Umpire.App.Features.Architectures.Slices.LoadArchitecture;

public sealed record LoadArchitectureRequest(IReadOnlyList<Compilation> Compilations, string Architecture): IMessage<Architecture>;
