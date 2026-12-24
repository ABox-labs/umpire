using Microsoft.CodeAnalysis;

namespace ABox.Umpire.App.Features.Validation.Domain.Shared;

public sealed record CheckResult(IReadOnlyList<Diagnostic> Diagnostics, int TypesChecked, int TypesWithNoConcept);
