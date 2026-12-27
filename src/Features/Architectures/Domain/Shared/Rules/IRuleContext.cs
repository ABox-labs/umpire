using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public interface IRuleContext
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

    string Description
    {
        get;
    }

    string FixTarget
    {
        get;
    }
}
