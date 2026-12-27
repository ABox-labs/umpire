using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public abstract record TargetSelector(Type Concept, IReadOnlyList<Trait<TypeContext>> Traits): ConceptSelector(Concept, Traits);
