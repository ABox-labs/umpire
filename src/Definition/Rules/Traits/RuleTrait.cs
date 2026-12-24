using ABox.Umpire.Definition.Traits;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Rules.Traits;

public abstract record RuleTrait(DiagnosticDescriptor DiagnosticDescriptor): Trait<TypeContext>(DiagnosticDescriptor);
