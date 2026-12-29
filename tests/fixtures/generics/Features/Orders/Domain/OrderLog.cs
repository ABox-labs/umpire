using Generics.Kernel;

namespace Generics.Features.Orders.Domain;

public sealed class OrderLog: IEventHandler<OrderPlaced>;
