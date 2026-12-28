namespace ABox.Umpire.Generators.Statements;

internal sealed record Word
{
    public Word(string name, string typeName, string baseName, string contextName, string parameters, string arguments, bool hasOnlyTrait)
    {
        Name = name;
        TypeName = typeName;
        BaseName = baseName;
        ContextName = contextName;
        Parameters = parameters;
        Arguments = arguments;
        HasOnlyTrait = hasOnlyTrait;
    }

    public string Name { get; }

    public string TypeName { get; }

    public string BaseName { get; }

    public string ContextName { get; }

    public string Parameters { get; }

    public string Arguments { get; }

    public bool HasOnlyTrait { get; }
}
