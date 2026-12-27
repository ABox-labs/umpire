using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures;

public sealed class Own
{
    private readonly OwnType<PlaceContext> place = new();
    private readonly OwnType<TypeContext> type = new();

    internal Own()
    {
    }

    public static implicit operator Trait<PlaceContext>(Own own) => own.place;

    public static implicit operator Trait<TypeContext>(Own own) => own.type;
}
