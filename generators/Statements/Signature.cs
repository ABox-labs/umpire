namespace ABox.Umpire.Generators.Statements;

internal sealed record Signature
{
    public Signature(params Parameter[] parameters)
    {
        Parameter[] types = parameters.Where(parameter => parameter.IsType).ToArray();
        string[] names = types.Length == 1 ? ["T"] : types.Select((_, index) => $"T{index + 1}").ToArray();
        Parameters = string.Join(", ", parameters.Select(parameter => parameter.Declaration));
        Arguments = string.Join(", ", parameters.Select(parameter => parameter.Argument(parameter.Name)));
        TypeParameters = string.Join(", ", names);
        OtherParameters = string.Join(", ", parameters.Except(types).Select(parameter => parameter.Declaration));
        TypeArguments = string.Join(", ", parameters.Select(parameter => parameter.Argument(parameter.IsType ? $"typeof({names[Array.IndexOf(types, parameter)]})" : parameter.Name)));
    }

    public string Parameters { get; }

    public string Arguments { get; }

    public string TypeParameters { get; }

    public string OtherParameters { get; }

    public string TypeArguments { get; }
}
