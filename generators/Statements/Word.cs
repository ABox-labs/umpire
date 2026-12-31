namespace ABox.Umpire.Generators.Statements;

internal sealed record Word
{
    public Word(string name, string typeName, string baseName, string contextName, int index, bool isShared, bool hasTypeAndTrait, string valueType, string constraint, Signature signature)
    {
        Name = name;
        TypeName = typeName;
        BaseName = baseName;
        ContextName = contextName;
        Index = index;
        IsShared = isShared;
        HasTypeAndTrait = hasTypeAndTrait;
        ValueType = valueType;
        Constraint = constraint;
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

    public string Constraint { get; }

    public Signature Signature { get; }

    public bool IsMember => BaseName is "TypeTrait" or "FilterTrait" or "PlacementTrait" or "ResultTrait";

    public bool HasParameters => Signature.Parameters.Length > 0;

    public bool HasResult => Signature.Parameters.Contains("ResultTrait?");

    public bool HasValue => ValueType.Length > 0;

    public bool IsSelector => BaseName.EndsWith("Selector", System.StringComparison.Ordinal);
}
