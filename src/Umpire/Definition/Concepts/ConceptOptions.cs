using Umpire.Definition.Rules;
using Umpire.Definition.Rules.Descriptors;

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

    internal IEnumerable<Descriptor> Descriptors(Type concept)
    {
        if(NameEndsWith is not null)
        {
            yield return new EndsWith(concept, NameEndsWith);
        }
    }
}
