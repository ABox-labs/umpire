namespace Uses.Storage;

public sealed class OrderStore
{
    public OrderStore Next => this;

    public int Count
    {
        get; set;
    }

    public static implicit operator int(OrderStore orderStore) => orderStore.Count;

    public static OrderStore operator +(OrderStore left, OrderStore right) => left.Count > right.Count ? left : right;
}
