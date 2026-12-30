namespace ABox.Umpire.Generators.Statements;

internal sealed record ArchitectureClass
{
    public ArchitectureClass(string name, string namespaceName, bool isSealed)
    {
        Name = name;
        NamespaceName = namespaceName;
        IsSealed = isSealed;
    }

    public string Name { get; }

    public string NamespaceName { get; }

    public bool IsSealed { get; }
}
