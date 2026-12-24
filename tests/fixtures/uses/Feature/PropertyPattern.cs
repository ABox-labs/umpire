using Uses.Shared;

namespace Uses.Feature;

public sealed class PropertyPattern
{
    public bool Run(Hub hub)
    {
        return hub is { Store: not null };
    }
}
