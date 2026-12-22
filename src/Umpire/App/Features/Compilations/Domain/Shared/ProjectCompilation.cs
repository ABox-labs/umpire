using Microsoft.CodeAnalysis.CSharp;

namespace Umpire.App.Features.Compilations.Domain.Shared;

public sealed record ProjectCompilation(CSharpCompilation Compilation, string Folder);
