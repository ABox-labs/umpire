using Uses.Shared;

namespace Uses.Feature;

public sealed class CustomOperator
{
    public void Run(Hub hub)
    {
        Hub.Print(hub.Find() + hub.Find());
    }
}
