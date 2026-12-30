namespace ABox.Umpire.Generators.Statements;

internal sealed record Word
{
    public Word(string name, string typeName, string baseName, string contextName, Signature signature)
    {
        Name = name;
        TypeName = typeName;
        BaseName = baseName;
        ContextName = contextName;
        Signature = signature;
    }

    public string Name { get; }

    public string TypeName { get; }

    public string BaseName { get; }

    public string ContextName { get; }

    public Signature Signature { get; }

    public bool IsForPlaces => ContextName.EndsWith(".PlaceContext", System.StringComparison.Ordinal);
}
