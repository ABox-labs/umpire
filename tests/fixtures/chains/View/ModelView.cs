using Chains.Model;

namespace Chains.View;

public sealed class ModelView(Order order)
{
    public string OrderText { get; } = order.ToString()!;
}
