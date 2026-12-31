using Negatives.Model;

namespace Negatives.Reader;

public sealed class OrderReader
{
    private readonly Order order = new();

    public Order Last()
    {
        return order;
    }
}
