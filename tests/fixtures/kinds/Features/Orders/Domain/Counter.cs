namespace Kinds.Features.Orders.Domain;

public sealed class Counter
{
    private int count;

    public int Next()
    {
        return count++;
    }
}
