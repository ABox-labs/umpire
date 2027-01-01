using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.LoadArchitecture;

internal sealed record LoadedApp(Solution Solution, Architecture Architecture, ArchitectureOptions ArchitectureOptions);
