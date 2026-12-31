namespace ABox.Umpire.Generators.Statements;

internal sealed record Word
{
    public Word(string name, string typeName, string baseName, string contextName, int index, bool isShared, bool hasTypeAndTrait, string valueType, Signature signature)
    {
        Name = name;
        TypeName = typeName;
        BaseName = baseName;
        ContextName = contextName;
        Index = index;
        IsShared = isShared;
        HasTypeAndTrait = hasTypeAndTrait;
        ValueType = valueType;
        Signature = signature;
    }

    public string Name { get; }

    public string TypeName { get; }

    public string BaseName { get; }

    public string ContextName { get; }

    public int Index { get; }

    public bool IsShared { get; }

    public bool HasTypeAndTrait { get; }

    public string ValueType { get; }

    public Signature Signature { get; }

    public bool IsMember => BaseName is "Trait" or "Count";

    public bool HasValue => ValueType.Length > 0;

    public bool IsSelector => BaseName.EndsWith("Selector", System.StringComparison.Ordinal);

}
