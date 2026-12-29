using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record ExceptGenericArgumentOf(Type Type, Trait<TypeContext>? Trait): ExceptNamedBy(new GenericArgument(), Type, Trait);
