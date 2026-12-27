using Chains.Report;
using Chains.Store;

namespace Chains.Screen.Home.Panel;

public sealed class HomePanel(StoreReport storeReport, OrderStore orderStore)
{
    public string StoreReportText { get; } = storeReport.ToString()!;

    public string OrderStoreText { get; } = orderStore.ToString()!;
}
