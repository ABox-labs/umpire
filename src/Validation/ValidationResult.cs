using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Validation;

public sealed record ValidationResult(IReadOnlyList<Diagnostic> Diagnostics, int TypesChecked, int TypesWithNoConcept);
