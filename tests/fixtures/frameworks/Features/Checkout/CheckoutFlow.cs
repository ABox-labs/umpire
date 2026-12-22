using Storage;

namespace Checkout;

public sealed class CheckoutFlow
{
    public OrderStore OrderStore { get; } = new OrderStore();
}
