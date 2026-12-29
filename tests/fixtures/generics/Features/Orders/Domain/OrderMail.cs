using Generics.Kernel;

namespace Generics.Features.Orders.Domain;

public sealed class OrderMail: IEventHandler<OrderPlaced>;
