namespace Umpire.Definition.Concepts;

public sealed class ConceptOptions(string folder)
{
    public string Folder { get; set; } = folder;

    public string? Namespace
    {
        get; set;
    }

    public string? NameEndsWith
    {
        get; set;
    }
}
