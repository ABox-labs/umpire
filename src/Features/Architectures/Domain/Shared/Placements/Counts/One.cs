namespace ABox.Umpire.Architectures.Placements.Counts;

public sealed record One: Count
{
    public override bool Accepts(int count)
    {
        return count == 1;
    }
}
