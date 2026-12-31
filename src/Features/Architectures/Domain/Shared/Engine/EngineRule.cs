using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine;

internal abstract class EngineRule
{
    public virtual bool Runs(ArchitectureOptions architectureOptions)
    {
        return true;
    }

    public abstract IEnumerable<Diagnostic> Check(EngineContext context);
}
