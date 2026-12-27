using Exact.Contracts;
using Exact.Domain.Shared;

namespace Exact.Domain;

public class Order
{
    public Price? Price
    {
        get; init;
    }

    public IMessage? Message
    {
        get; init;
    }

    public IRequest? Request
    {
        get; init;
    }
}
