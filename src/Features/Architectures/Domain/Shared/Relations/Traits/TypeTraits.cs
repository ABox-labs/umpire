namespace ABox.Umpire.Architectures.Relations.Traits;

public static class TypeTraits
{
    public static Trait Record { get; } = new("Record", type => type.IsRecord);

    public static Trait Abstract { get; } = new("Abstract", type => type.IsAbstract);

    public static Trait Sealed { get; } = new("Sealed", type => type.IsSealed);
}
