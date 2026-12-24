using Levels.Model;
using Levels.Shared;

namespace Levels.Reader;

internal abstract class InternalReader(Order order): IHandle<Order>
{
    public int Handle(Order message)
    {
        return message.Id + order.Id;
    }
}
