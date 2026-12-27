using Chains.Store;

namespace Chains.Report;

public sealed class StoreReport(OrderStore orderStore)
{
    public string OrderStoreText { get; } = orderStore.ToString()!;
}
