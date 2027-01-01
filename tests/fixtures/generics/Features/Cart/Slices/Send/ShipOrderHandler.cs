using Generics.Features.Orders.Slices.Ship;
using Generics.Kernel;

namespace Generics.Features.Cart.Slices.Send;

public sealed class ShipOrderHandler: IHandler<ShipOrder, ShipResult>;
