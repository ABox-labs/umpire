using ABox.Umpire.Architectures.Connections;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures;

public sealed class AppModel
{
    internal AppModel(Solution solution, IReadOnlyList<Compilation> compilations)
    {
        Solution = solution;
        SourceTypes = new SourceTypes(solution, compilations);
        Types = SourceTypes.All().ToArray();
        TypeConnections = new TypeConnections(Types, SourceTypes);
    }

    public Solution Solution
    {
        get;
    }

    public IReadOnlyList<INamedTypeSymbol> Types
    {
        get;
    }

    public TypeConnections TypeConnections
    {
        get;
    }

    internal SourceTypes SourceTypes
    {
        get;
    }
}
