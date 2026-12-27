using Nesting.Domain;
using Nesting.Domain.Shared;

namespace Nesting.Storage;

public class OrderStore
{
    public Order? Order
    {
        get; init;
    }

    public Price? Price
    {
        get; init;
    }
}
