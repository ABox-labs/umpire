using Chains.Store;

namespace Chains.Module.Shop.Panel;

public sealed class ShopPanel(OrderStore orderStore)
{
    public string OrderStoreText { get; } = orderStore.ToString()!;
}
