namespace ABox.Umpire.App.Features.Compilations.Domain.Shared;

public sealed class BuildException(string message): Exception(message);
