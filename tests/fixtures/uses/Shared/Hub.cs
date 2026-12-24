using Uses.Storage;

namespace Uses.Shared;

public sealed class Hub
{
    public OrderStore Store { get; set; } = new OrderStore();

    public IReadOnlyList<OrderStore> Stores { get; } = [];

    public OrderStore this[int index] => Stores[index];

    public OrderStore Find()
    {
        return Store;
    }

    public static void Print(object value)
    {
        Console.WriteLine(value);
    }
}
