namespace Levels.Shared;

public abstract class HandlerBase<TMessage>
{
    public abstract TMessage Last();
}
