using Generics.Kernel;

namespace Generics.Features.Orders.Slices.Place;

public sealed record PlaceOrder: ICommand<PlaceOrderReceipt>;
