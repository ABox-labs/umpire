using Microsoft.CodeAnalysis;
using Umpire.Definition.Traits;

namespace Umpire.Definition.Rules.Traits;

public abstract record RuleTrait(DiagnosticDescriptor DiagnosticDescriptor): Trait<TypeContext>(DiagnosticDescriptor);
