namespace ABox.Umpire.Architectures.Placements.Traits;

public sealed record Required: CountTrait
{
    protected override bool Accepts(int count)
    {
        return count > 0;
    }
}
