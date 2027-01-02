using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine;

internal abstract class EngineRule: IFindingPart
{
    public abstract IEnumerable<Finding> Check(EngineContext context);

    IEnumerable<IFindingPart> IFindingPart.Parts => [this];

    void IFindingPart.Write(Finding finding, IRuleContext context)
    {
        WriteFinding(finding);
    }

    protected virtual void WriteFinding(Finding finding)
    {
    }

    protected Finding Finding(IRuleContext subject, Location location, string message, params IFindingPart[] parts)
    {
        return new Finding(subject, location, []) { Id = GetType().Word(), Message = message, Sources = [new FindingSource(this, subject), .. parts.Select(part => new FindingSource(part, subject))] };
    }
}
