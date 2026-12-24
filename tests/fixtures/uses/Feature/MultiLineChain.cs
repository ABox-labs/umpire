using Uses.Shared;

namespace Uses.Feature;

public sealed class MultiLineChain
{
    public int Run(Hub hub)
    {
        return hub
            .Find()
            .Count;
    }
}
