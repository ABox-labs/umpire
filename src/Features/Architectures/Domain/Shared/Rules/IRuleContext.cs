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

    internal string Description
    {
        get;
    }

    internal string FixTarget
    {
        get;
    }

    internal bool Replaces(Type near, Type far);
}
