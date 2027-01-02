using System.Text;

namespace AppData.Features.Cart;

public sealed class CartLine
{
    public string Text { get; } = Encoding.UTF8.EncodingName;
}

public sealed class CartTotal;
