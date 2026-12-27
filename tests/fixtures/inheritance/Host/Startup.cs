using Inheritance.Infra;

namespace Inheritance.Host;

public class Startup: IRequest
{
    public Reader? Reader
    {
        get; init;
    }
}
