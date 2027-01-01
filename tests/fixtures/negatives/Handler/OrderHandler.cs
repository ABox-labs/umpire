using Negatives.Model;

namespace Negatives.Handler;

public sealed class OrderHandler
{
    private readonly Order order = new();

    public Order Last()
    {
        return order;
    }
}
