using Relations.Contracts;
using Relations.Features.Billing.Slices.Invoice;
using Relations.Storage;

namespace Relations.Features.Checkout.Slices.Pay;

public sealed record PaySlice(InvoiceSlice InvoiceSlice, OrderContract OrderContract, OrderStore OrderStore);
