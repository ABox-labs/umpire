using Chains.Store;

namespace Chains.Job;

public sealed class StoreJob(OrderStore orderStore, BaseStore baseStore)
{
    public string OrderStoreText { get; } = orderStore.ToString()!;

    public string BaseStoreText { get; } = baseStore.ToString()!;
}
