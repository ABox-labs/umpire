namespace ABox.Umpire.Architectures.Placements.Counts;

public sealed record Required: Count
{
    public override bool Accepts(int count)
    {
        return count > 0;
    }
}
