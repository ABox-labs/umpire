using Generics.Kernel;

namespace Generics.Features.Orders.Slices.Merge;

public sealed class MergeHandler: IHandler<MergeOrder, MergeResult>, IHandler<SplitOrder, MergeResult>;
