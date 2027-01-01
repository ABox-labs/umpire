namespace Leaves.Domain;

public sealed class CloseJob
{
    public Order? Order
    {
        get; init;
    }

    public OpenJob? Next
    {
        get; init;
    }
}
