namespace Kinds.Kernel;

public interface IHandler: IBehaviour;

public interface IHandler<TMessage>: IHandler where TMessage : IMessage;
