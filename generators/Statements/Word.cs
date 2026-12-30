namespace ABox.Umpire.Generators.Statements;

internal sealed record Word
{
    public Word(string name, string typeName, string baseName, string contextName, bool isShared, Signature signature)
    {
        Name = name;
        TypeName = typeName;
        BaseName = baseName;
        ContextName = contextName;
        IsShared = isShared;
        Signature = signature;
    }

    public string Name { get; }

    public string TypeName { get; }

    public string BaseName { get; }

    public string ContextName { get; }

    public bool IsShared { get; }

    public Signature Signature { get; }

    public bool IsForPlaces => ContextName.EndsWith(".PlaceContext", System.StringComparison.Ordinal);
}
