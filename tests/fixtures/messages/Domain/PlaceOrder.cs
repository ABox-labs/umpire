using Messages.Contracts;

namespace Messages.Domain;

public class PlaceOrder: ICommand
{
    public int Count
    {
        get; set;
    }
}
