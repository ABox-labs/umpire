using Uses.Shared;

namespace Uses.Feature;

public sealed class Anonymous
{
    public void Run()
    {
        Hub.Print(new { Left = 1 });
    }
}
