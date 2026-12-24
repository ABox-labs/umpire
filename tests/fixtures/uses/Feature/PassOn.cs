using Uses.Shared;

namespace Uses.Feature;

public sealed class PassOn
{
    public void Run(Hub hub)
    {
        Hub.Print(hub.Find());
    }
}
