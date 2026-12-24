using Uses.Shared;
using Uses.Storage;

namespace Uses.Feature;

public sealed class AttributeUse
{
    [Stored]
    public void Run()
    {
        Hub.Print(1);
    }
}
