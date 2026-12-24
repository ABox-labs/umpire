namespace ABox.Umpire.Definition.Concepts;

public sealed class ConceptOptions(string folder)
{
    public string Folder { get; set; } = folder;

    public string? NameEndsWith
    {
        get; set;
    }
}
