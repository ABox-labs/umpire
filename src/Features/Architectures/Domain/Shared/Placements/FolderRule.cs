using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements;

public sealed class FolderRule: Rule<PlaceContext>
{
    private readonly Type concept;

    internal FolderRule(Type concept)
    {
        this.concept = concept;
    }

    internal bool Selects(Placement placement)
    {
        return placement.Concept?.GetType() == concept;
    }

    private protected override bool Covers(PlaceContext context)
    {
        return context.IsFolder && Selects(context.Placement);
    }
}
