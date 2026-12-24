using Uses.Shared;

namespace Uses.Feature;

public sealed class ShortNew
{
    public void Run(Hub hub)
    {
        hub.Store = new();
    }
}
