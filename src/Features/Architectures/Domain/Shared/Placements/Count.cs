namespace ABox.Umpire.Architectures.Placements;

public abstract record Count
{
    public abstract bool Accepts(int count);

    public sealed override string ToString()
    {
        return GetType().Name;
    }
}
