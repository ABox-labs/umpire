using Levels.Model;

namespace Levels.Contract;

public class PublicContract(Order order)
{
    public Order? Field = new(1);

    public event Action<Order>? Changed;

    public List<Order> Orders { get; } = [];

    public Order Copy()
    {
        return new Order(order.Id);
    }

    protected void Keep(Order kept)
    {
        Field = kept;
        Changed?.Invoke(kept);
    }

    public sealed class Constraint<TOrder> where TOrder : Order;

    private static class Hidden
    {
        public static Order? Order = new(2);
    }
}
