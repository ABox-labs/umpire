using Levels.Model;
using Levels.Shared;

namespace Levels.Worker;

public sealed class OrderWorker: HandlerBase<Order>, IHandle<Order>
{
    public int Handle(Order message)
    {
        return message.Id;
    }

    public override Order Last()
    {
        throw new NotSupportedException();
    }

    public Order Extra()
    {
        return Last();
    }
}
