using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Descriptors;

public static class TypeDescriptors
{
    public static Descriptor<TypeContext> Record { get; } = new Record();

    public static Descriptor<TypeContext> Abstract { get; } = new Abstract();

    public static Descriptor<TypeContext> Sealed { get; } = new Sealed();
}
