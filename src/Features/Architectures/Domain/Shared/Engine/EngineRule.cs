using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine;

internal abstract class EngineRule
{
    public abstract IEnumerable<Finding> Check(EngineContext context);

    protected internal virtual void WriteFinding(Finding finding)
    {
    }

    protected Finding Finding(IRuleContext subject, Location location, string message, params object[] parts)
    {
        return new Finding(subject, location, []) { Id = GetType().Word(), Message = message, Sources = [new FindingSource(this, subject), .. parts.Select(part => new FindingSource(part, subject))] };
    }
}
