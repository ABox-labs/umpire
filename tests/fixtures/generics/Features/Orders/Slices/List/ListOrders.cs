using Generics.Kernel;

namespace Generics.Features.Orders.Slices.List;

public sealed record ListOrders: ICommand<Dictionary<string, OrderRow[]>>;
