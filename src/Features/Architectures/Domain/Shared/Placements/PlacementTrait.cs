using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements;

public abstract record PlacementTrait: Trait<PlacementTrait>
{
    public static PlacementTrait operator &(PlacementTrait left, PlacementTrait right) => left.Join(Operation.And, right);

    public static PlacementTrait operator |(PlacementTrait left, PlacementTrait right) => left.Join(Operation.Or, right);

    public static PlacementTrait operator !(PlacementTrait trait) => trait.Operation == Operation.Not ? trait.Left! : trait.Join(Operation.Not, trait);

    internal bool Permits(PlaceContext place, TypeContext type)
    {
        if(!IsJoined)
        {
            return Accepts(place, type);
        }
        return Operation.Holds(Parts(Operation).Select(trait => trait.Permits(place, type)));
    }

    protected abstract bool Accepts(PlaceContext place, TypeContext type);
}
