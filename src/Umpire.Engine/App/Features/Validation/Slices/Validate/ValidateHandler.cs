using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Umpire.Definition.Architectures;
using Umpire.Engine.App.Features.Validation.Domain;
using Umpire.Engine.App.Features.Validation.Domain.Shared;
using Umpire.Engine.App.Features.Validation.Infrastructure;
using Umpire.Engine.App.Plugins.Compilations.Infrastructure;

namespace Umpire.Engine.App.Features.Validation.Slices.Validate;

public static class ValidateHandler
{
    public static async Task<Report> HandleAsync(ValidateCommand command, CancellationToken cancellationToken)
    {
        CSharpCommandLineArguments arguments = await CompilerArguments.ReadAsync(command.Project, cancellationToken);
        CSharpCompilation compilation = CompilationReader.Read(arguments);
        Architecture architecture = ArchitectureLoader.Load(compilation);
        ConceptMap conceptMap = PathStrategy.Map(architecture.Placement(), compilation, arguments.BaseDirectory!);
        Diagnostic[] diagnostics = architecture.RuleBook().Denies
            .SelectMany(denies => DeniesCheck.Run(denies, conceptMap, compilation))
            .OrderBy(diagnostic => diagnostic.Location.SourceTree?.FilePath, StringComparer.Ordinal)
            .ThenBy(diagnostic => diagnostic.Location.SourceSpan.Start)
            .ToArray();
        return new Report(diagnostics);
    }
}
