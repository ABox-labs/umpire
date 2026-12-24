namespace Levels.Shared;

public interface IHandle<TMessage>
{
    int Handle(TMessage message);
}
