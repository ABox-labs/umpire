using Microsoft.CodeAnalysis;

namespace Umpire.App.Features.Validation.Domain.Shared;

public sealed record CheckResult(IReadOnlyList<Diagnostic> Diagnostics, int TypesChecked, int TypesWithNoConcept);
