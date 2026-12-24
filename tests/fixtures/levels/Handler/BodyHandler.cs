using Levels.Model;
using Levels.Shared;

namespace Levels.Handler;

public sealed class BodyHandler: HandlerBase<Order>, IHandle<Order>
{
    public int Handle(Order message)
    {
        return message.Id;
    }

    public override Order Last()
    {
        throw new NotSupportedException();
    }
}
