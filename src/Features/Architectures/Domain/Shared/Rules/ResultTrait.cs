using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Rules;

public abstract record ResultTrait: Trait<ResultTrait>, IPlacementTrait
{
    public abstract bool Check(IReadOnlyList<IRuleContext> matches);
}
