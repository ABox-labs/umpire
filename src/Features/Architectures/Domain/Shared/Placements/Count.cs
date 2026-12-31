namespace ABox.Umpire.Architectures.Placements;

public abstract record Count: PlacementTrait
{
    public abstract bool Accepts(int count);
}
