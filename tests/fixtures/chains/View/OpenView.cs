using Chains.Model;

namespace Chains.View;

public class OpenView(Order order)
{
    public string OrderText { get; } = order.ToString()!;
}
