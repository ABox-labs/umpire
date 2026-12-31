namespace ABox.Umpire.Architectures.Placements.Counts;

public sealed record AtMostOne: Count
{
    public override bool Accepts(int count)
    {
        return count <= 1;
    }
}
