using Levels.Model;
using Levels.Shared;

namespace Levels.Handler;

public sealed class ExtraHandler: HandlerBase<Order>, IHandle<Order>
{
    public int Handle(Order message)
    {
        return 0;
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
