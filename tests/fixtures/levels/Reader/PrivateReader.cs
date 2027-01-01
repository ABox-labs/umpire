using Levels.Model;

namespace Levels.Reader;

public sealed class PrivateReader
{
    private readonly Order order;

    public PrivateReader(Order order)
    {
        this.order = order;
    }

    public int Read()
    {
        Order copy = Copy(order);
        return copy.Id;
    }

    private static Order Copy(Order order)
    {
        return order with { Id = 2 };
    }
}
