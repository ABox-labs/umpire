using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Steps;

public sealed class PlaceTraits: TraitChain<PlaceTraits, PlaceContext>
{
    internal PlaceTraits(FolderRule folderRule, Trait<PlaceContext> trait) : base(folderRule, part => new Are<PlaceContext>(part) { Subject = folderRule.Subject }, trait)
    {
    }
}
