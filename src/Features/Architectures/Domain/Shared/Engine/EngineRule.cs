using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine;

internal abstract class EngineRule
{
    public abstract IEnumerable<Diagnostic> Check(EngineContext context);
}
