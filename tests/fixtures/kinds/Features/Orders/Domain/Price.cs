using Kinds.Features.Orders.Slices.Show;

namespace Kinds.Features.Orders.Domain;

public sealed record Price(int Value)
{
    public const string Currency = "EUR";

    public ShowOrder? Source { get; init; }
}
