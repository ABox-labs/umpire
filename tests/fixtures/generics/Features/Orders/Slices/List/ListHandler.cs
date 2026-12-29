using Generics.Kernel;

namespace Generics.Features.Orders.Slices.List;

public abstract class ListHandler<TCommand, TResponse>: IHandler<TCommand, TResponse> where TCommand : ICommand<TResponse>;
