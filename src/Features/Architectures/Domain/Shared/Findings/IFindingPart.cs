using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Findings;

internal interface IFindingPart
{
    IEnumerable<IFindingPart> Parts
    {
        get;
    }

    void Write(Finding finding, IRuleContext context);
}
