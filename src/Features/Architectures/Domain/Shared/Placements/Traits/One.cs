namespace ABox.Umpire.Architectures.Placements.Traits;

public sealed record One: CountTrait
{
    protected override bool Accepts(int count)
    {
        return count == 1;
    }
}
