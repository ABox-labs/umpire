using Storage;

namespace Features;

public sealed record Checkout(OrderStore OrderStore)
{
    public int Count => "not a number";
}
