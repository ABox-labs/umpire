using Separate.Contract;

namespace Separate.View;

public sealed class OrderView
{
    internal int Amount(OrderContract orderContract)
    {
        return orderContract
            .Order
            .Money
            .Amount;
    }
}
