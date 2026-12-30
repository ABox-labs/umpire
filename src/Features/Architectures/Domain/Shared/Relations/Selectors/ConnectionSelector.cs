using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public abstract record ConnectionSelector(ConnectionKind ConnectionKind, Type Type, Trait<TypeContext>? Trait): Selector;
