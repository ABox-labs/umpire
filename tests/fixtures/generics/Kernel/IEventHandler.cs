namespace Generics.Kernel;

public interface IEventHandler<TEvent> where TEvent : IEvent;
