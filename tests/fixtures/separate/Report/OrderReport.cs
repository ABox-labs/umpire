using Separate.Contract;

namespace Separate.Report;

public sealed class OrderReport
{
    internal int Amount(OrderContract orderContract)
    {
        return orderContract
            .Order
            .Money
            .Amount;
    }
}
