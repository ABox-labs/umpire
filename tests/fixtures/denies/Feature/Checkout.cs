using Denies.Storage;

namespace Denies.Feature;

public sealed class Checkout
{
    private readonly OrderStore orderStore = new();

    public int Count()
    {
        return orderStore.Count + new OrderStore().Count;
    }
}
