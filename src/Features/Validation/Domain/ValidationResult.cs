using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Validation;

internal sealed record ValidationResult(IReadOnlyList<Diagnostic> Diagnostics, int TypesChecked, int TypesWithNoConcept);
