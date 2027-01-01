using Negatives.Model;

namespace Negatives.Contract;

public sealed class OrderContract
{
    private readonly Order order = new();

    public Order Last()
    {
        return order;
    }
}
