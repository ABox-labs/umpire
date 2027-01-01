using Generics.Features.Orders.Slices.List;
using Generics.Features.Orders.Slices.Place;
using Generics.Features.Orders.Slices.Tag;

namespace Generics.Features.Cart.Slices.Show;

public sealed class CartView
{
    public PlaceOrder? Command { get; set; }

    public PlaceOrderReceipt? Response { get; set; }

    public OrderRow? Row { get; set; }

    public Draft? Denied { get; set; }

    public Label? DeniedLabel { get; set; }
}
