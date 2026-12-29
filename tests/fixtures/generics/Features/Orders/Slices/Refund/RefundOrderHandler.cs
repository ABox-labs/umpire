using Generics.Kernel;

namespace Generics.Features.Orders.Slices.Refund;

public sealed class RefundOrderHandler: IHandler<RefundOrder, RefundNote>;
