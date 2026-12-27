namespace ABox.Umpire.Architectures.Placements.Traits;

public sealed record AtMost(int Maximum): CountTrait
{
    protected override bool Accepts(int count)
    {
        return count <= Maximum;
    }
}
