using Uses.Storage;

namespace Uses.Feature;

public sealed class NameOf
{
    public string Run()
    {
        return nameof(OrderStore);
    }
}
