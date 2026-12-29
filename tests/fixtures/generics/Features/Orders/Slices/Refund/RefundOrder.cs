using Generics.Kernel;

namespace Generics.Features.Orders.Slices.Refund;

public sealed record RefundOrder: ICommand<RefundResult>;
