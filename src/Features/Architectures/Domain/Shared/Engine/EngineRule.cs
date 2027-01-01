using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine;

internal abstract class EngineRule
{
    public abstract IEnumerable<Diagnostic> Check(EngineContext context);

    protected Diagnostic Finding(Location location, string message)
    {
        return Findings.Create(GetType(), location, message);
    }
}
