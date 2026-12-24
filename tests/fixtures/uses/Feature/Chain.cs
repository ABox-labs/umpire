using Uses.Shared;

namespace Uses.Feature;

public sealed class Chain
{
    public int Run(Hub hub)
    {
        return hub.Store.Next.Count;
    }
}
