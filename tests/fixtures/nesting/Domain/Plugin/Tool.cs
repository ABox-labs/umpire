using Nesting.Storage;

namespace Nesting.Domain.Plugin;

public class Tool
{
    public Table? Table
    {
        get; init;
    }

    public Order? Order
    {
        get; init;
    }
}
