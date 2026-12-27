using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Traits;

public sealed record AtMost(int Maximum): Trait<PlaceContext>
{
    public override string Text => $"AtMost({Maximum})";

    public override bool Matches(PlaceContext context)
    {
        return context.Count <= Maximum;
    }
}
