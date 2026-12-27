namespace Kinds.Features.Orders.Domain;

public sealed class Clock
{
    public event Action? Changed;

    public void Change()
    {
        Changed?.Invoke();
    }
}
