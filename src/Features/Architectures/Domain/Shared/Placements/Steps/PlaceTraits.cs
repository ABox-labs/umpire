using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Steps;

public sealed class PlaceTraits: TraitChain<PlaceTraits, PlaceContext>
{
    internal PlaceTraits(PlaceRule placeRule, Func<Trait<PlaceContext>, Evaluator<PlaceContext>> create, Trait<PlaceContext> trait) : base(placeRule, create, trait)
    {
    }
}
