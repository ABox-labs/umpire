using Messages.Domain;
using Messages.Domain.Shared;

namespace Messages.Infra;

public class Sender
{
    public Order? Order
    {
        get; init;
    }

    public GetOrder? GetOrder
    {
        get; init;
    }

    public PlaceOrder? PlaceOrder
    {
        get; init;
    }

    public PriceChanged? PriceChanged
    {
        get; init;
    }
}
