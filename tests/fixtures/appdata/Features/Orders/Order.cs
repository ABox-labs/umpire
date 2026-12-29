using System.Text.Json;

namespace AppData.Features.Orders;

public sealed class Order
{
    public string Text()
    {
        return JsonSerializer.Serialize(this);
    }
}
