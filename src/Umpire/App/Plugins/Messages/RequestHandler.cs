namespace Umpire.App.Plugins.Messages;

public abstract class RequestHandler<TRequest, TResult> where TRequest : Request<TResult>
{
    public abstract Task<TResult> HandleAsync(TRequest request, CancellationToken cancellationToken);
}
