using Uses.Shared;

namespace Uses.Feature;

public sealed class GenericArgument
{
    public int Run(Hub hub)
    {
        return hub.Stores.Count;
    }
}
