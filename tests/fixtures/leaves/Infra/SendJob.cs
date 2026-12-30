using Leaves.Domain;
using Leaves.Shared;

namespace Leaves.Infra;

public class SendJob: IMessage
{
    public OpenJob? Before
    {
        get; init;
    }
}
