using Relations.Contracts;

namespace Relations.Features.Billing.Slices.Refund;

public sealed record RefundSlice(OrderContract.Line Line);
