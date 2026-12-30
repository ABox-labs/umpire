namespace ABox.Umpire.Generators.Statements;

internal sealed record Word
{
    public Word(string name, string typeName, string baseName, string contextName, string parameters, string arguments, string parameterTypes)
    {
        Name = name;
        TypeName = typeName;
        BaseName = baseName;
        ContextName = contextName;
        Parameters = parameters;
        Arguments = arguments;
        ParameterTypes = parameterTypes;
    }

    public string Name { get; }

    public string TypeName { get; }

    public string BaseName { get; }

    public string ContextName { get; }

    public string Parameters { get; }

    public string Arguments { get; }

    public string ParameterTypes { get; }

    public bool IsForPlaces => ContextName.EndsWith(".PlaceContext", System.StringComparison.Ordinal);

    public bool HasOnlyTrait => ParameterTypes == "Trait";

    public bool HasTypeAndTrait => ParameterTypes == "Type,Trait";
}
