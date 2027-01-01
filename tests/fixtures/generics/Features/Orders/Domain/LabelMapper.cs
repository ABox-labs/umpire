using Generics.Kernel;

namespace Generics.Features.Orders.Domain;

public sealed class LabelMapper: Mapper<string, string>, IValidator<Item>;
