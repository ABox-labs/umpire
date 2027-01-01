using Negatives.Model;

namespace Negatives.Worker;

public sealed class OrderWorker
{
    private readonly Order order = new();

    public Order Last()
    {
        return order;
    }
}
