using Generics.Kernel;

namespace Generics.Features.Orders.Domain;

public sealed class OrderCheck
{
    public ICommand<int>? Denied { get; set; }
}
