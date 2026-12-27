using Chains.Model;
using Chains.Store;

namespace Chains.Report;

public sealed class BothReport(OrderStore orderStore, Order order)
{
    public string OrderStoreText { get; } = orderStore.ToString()!;

    public string OrderText { get; } = order.ToString()!;
}
