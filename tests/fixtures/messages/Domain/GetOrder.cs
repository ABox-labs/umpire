using Messages.Contracts;

namespace Messages.Domain;

public sealed record GetOrder: IRequest
{
    public int Count
    {
        get; set;
    }
}
