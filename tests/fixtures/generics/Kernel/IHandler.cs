namespace Generics.Kernel;

public interface IHandler<TCommand, TResponse> where TCommand : ICommand<TResponse>;
