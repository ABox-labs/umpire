using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Traits;

public sealed record Open: Trait<PlaceContext>
{
    internal override object Topic => new Closed();

    protected override bool Check(PlaceContext context)
    {
        return true;
    }
}
