using ABox.Umpire.Architectures.Findings;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine;

internal abstract class EngineRule
{
    public abstract IEnumerable<FindingContext> Check(EngineContext context);

    protected FindingContext Finding(Location location, string message, params FindingLine[] lines)
    {
        return new FindingContext(GetType(), location, message) { Lines = lines };
    }
}
