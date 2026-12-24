using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Descriptors;

public static class PlaceDescriptors
{
    public static Descriptor<PlaceContext> Required { get; } = new Required();

    public static Descriptor<PlaceContext> One { get; } = new One();

    public static Descriptor<PlaceContext> Exclusive { get; } = new Exclusive();

    public static Descriptor<PlaceContext> Open { get; } = new Open();

    public static Descriptor<PlaceContext> AtMost(int maximum)
    {
        return new AtMost(maximum);
    }
}
