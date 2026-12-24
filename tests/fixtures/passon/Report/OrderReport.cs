using Passon.Contract;

namespace Passon.Report;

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
