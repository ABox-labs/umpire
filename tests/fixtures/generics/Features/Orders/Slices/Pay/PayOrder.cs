using Generics.Kernel;

namespace Generics.Features.Orders.Slices.Pay;

public sealed record PayOrder: ICommand<PayResult>;
