using Relations.Features.Billing.Slices.Refund;
using Relations.Features.Billing.Storage;

namespace Relations.Features.Billing.Slices.Invoice;

public sealed record InvoiceSlice(RefundSlice RefundSlice, BillingStore BillingStore);
