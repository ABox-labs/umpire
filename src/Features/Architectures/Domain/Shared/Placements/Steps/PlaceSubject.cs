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

    public PlaceTarget Has<T>(Trait<PlaceContext>? trait = null)
    {
        Then(new Has(typeof(T), trait));
        return new PlaceTarget(folderRule);
    }

    public PlaceTraits Are(Trait<PlaceContext> trait)
    {
        return new PlaceTraits(folderRule, trait);
    }

    public void Then(Evaluator<PlaceContext> evaluator)
    {
        folderRule.Evaluator = evaluator;
    }
}
