using Generics.Kernel;

namespace Generics.Features.Orders.Slices.Merge;

public sealed record SplitOrder: ICommand<MergeResult>;
