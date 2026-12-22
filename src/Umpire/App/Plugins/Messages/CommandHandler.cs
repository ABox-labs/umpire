namespace Umpire.App.Plugins.Messages;

public abstract class CommandHandler<TCommand, TResult> where TCommand : Command<TResult>
{
    public abstract Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken);
}
