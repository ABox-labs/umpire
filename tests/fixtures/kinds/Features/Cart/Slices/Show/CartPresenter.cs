using System.Text;
using Kinds.Features.Orders.Slices.Pay;
using Kinds.Features.Orders.Slices.Show;
using Kinds.Kernel;

namespace Kinds.Features.Cart.Slices.Show;

public sealed class CartPresenter: Presenter
{
    public ShowOrder? Allowed { get; set; }

    public PayOrder? Denied { get; set; }

    public IBehaviour? DeniedBehaviour { get; set; }

    public IHandler? AllowedHandler { get; set; }

    public string Text => new StringBuilder("cart").ToString();
}
