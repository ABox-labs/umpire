namespace Generics.Features.Orders.Slices.Place;

public sealed record Envelope<TContent>(TContent Content);
