using ABox.Umpire.Architectures.Walk;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations;

internal sealed record TypeRelation(TypeContext Subject, TypeContext Used, IReadOnlyList<Location> Locations, IReadOnlyCollection<RelationTrait> Traits)
{
    public bool Has<TTrait>() where TTrait : RelationTrait
    {
        return Traits.OfType<TTrait>().Any();
    }
}
