using Relations.Contracts;
using Relations.Features.Billing.Slices.Refund;

namespace Relations.Storage;

public sealed record OrderStore(OrderContract OrderContract, RefundSlice? RefundSlice);
