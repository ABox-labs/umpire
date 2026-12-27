using ABox.Umpire.Architectures.Placements.Evaluators;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Steps;

public sealed class PlaceSubject
{
    private readonly FolderRule folderRule;

    internal PlaceSubject(FolderRule folderRule)
    {
        this.folderRule = folderRule;
    }

    public PlaceTarget Has<T>(params Trait<PlaceContext>[] traits)
    {
        Then(new Has(typeof(T), traits));
        return new PlaceTarget(folderRule);
    }

    public void Then(Evaluator<PlaceContext> evaluator)
    {
        folderRule.Evaluator = evaluator;
    }
}
