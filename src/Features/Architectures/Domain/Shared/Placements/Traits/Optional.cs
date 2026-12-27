namespace ABox.Umpire.Architectures.Placements.Traits;

public sealed record Optional: CountTrait
{
    protected override bool Accepts(int count)
    {
        return true;
    }
}
