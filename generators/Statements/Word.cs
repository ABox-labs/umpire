namespace ABox.Umpire.Generators.Statements;

internal sealed record Word
{
    public Word(string name, string typeName, string baseName, string contextName, bool isShared, bool hasTypeAndTrait, Signature signature)
    {
        Name = name;
        TypeName = typeName;
        BaseName = baseName;
        ContextName = contextName;
        IsShared = isShared;
        HasTypeAndTrait = hasTypeAndTrait;
        Signature = signature;
    }

    public string Name { get; }

    public string TypeName { get; }

    public string BaseName { get; }

    public string ContextName { get; }

    public bool IsShared { get; }

    public bool HasTypeAndTrait { get; }

    public Signature Signature { get; }

    public bool IsForPlaces => ContextName.EndsWith(".PlaceContext", System.StringComparison.Ordinal);
}
