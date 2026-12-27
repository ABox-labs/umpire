using ABox.Umpire.Architectures.Placements.Evaluators;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Steps;

public sealed class PlaceTarget: Chain<PlaceTarget, PlaceContext>
{
    private readonly FolderRule folderRule;

    internal PlaceTarget(FolderRule folderRule)
    {
        this.folderRule = folderRule;
    }

    private protected override PlaceTarget Repeat<T>(Operation operation, Trait<PlaceContext>? trait)
    {
        folderRule.Evaluator = folderRule.Evaluator!.Join(operation, new Has(typeof(T), trait));
        return this;
    }
}
