using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Steps;

public sealed class PlaceTraits: TraitChain<PlaceTraits, PlaceContext>
{
    internal PlaceTraits(PlaceRule placeRule, Trait<PlaceContext> trait) : base(placeRule, part => new Are<PlaceContext>(part) { Subject = placeRule.Subject }, trait)
    {
    }
}
