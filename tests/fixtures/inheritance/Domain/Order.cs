using Inheritance.Domain.Shared;
using Inheritance.Storage;

namespace Inheritance.Domain;

public class Order
{
    public Price? Price
    {
        get; init;
    }

    public Table? Table
    {
        get; init;
    }
}
