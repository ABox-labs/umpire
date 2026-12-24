using Uses.Shared;

namespace Uses.Feature;

public sealed class ImplicitConversion
{
    public int Run(Hub hub)
    {
        return hub.Find();
    }
}
