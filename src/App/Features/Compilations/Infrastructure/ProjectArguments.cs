namespace ABox.Umpire.App.Features.Compilations.Infrastructure;

internal sealed record ProjectArguments(string Project, IReadOnlyList<string> Arguments)
{
    public string AssemblyName { get; } = Path.GetFileNameWithoutExtension(Arguments.First(argument => argument.StartsWith("/out:", StringComparison.Ordinal)));

    public bool References(ProjectArguments project)
    {
        return Arguments.Any(project.IsReference);
    }

    public bool IsReference(string argument)
    {
        return argument.StartsWith("/reference:", StringComparison.Ordinal) && Path.GetFileNameWithoutExtension(argument) == AssemblyName;
    }
}
