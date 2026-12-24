using Uses.Shared;

namespace Uses.Feature;

public sealed class Indexer
{
    public void Run(Hub hub)
    {
        Hub.Print(hub[0]);
    }
}
