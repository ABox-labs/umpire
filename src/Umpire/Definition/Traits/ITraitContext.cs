using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Traits;

public interface ITraitContext
{
    Location Location
    {
        get;
    }

    string ConceptName
    {
        get;
    }

    string Name
    {
        get;
    }
}
