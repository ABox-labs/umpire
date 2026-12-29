using Generics.Kernel;

namespace Generics.Features.Orders.Slices.Close;

public sealed record CloseOrder: ICommand<CloseResult>
{
    public sealed class Handler: IHandler<CloseOrder, CloseResult>;
}
