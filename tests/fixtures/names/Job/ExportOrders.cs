using Names.Store;

namespace Names.Job;

public class ExportOrders
{
    public OrderCache? OrderCache { get; init; }

    public OrderStore? OrderStore { get; init; }
}
