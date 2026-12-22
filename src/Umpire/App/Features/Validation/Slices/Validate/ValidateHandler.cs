using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Umpire.App.Features.Validation.Domain.Shared;
using Umpire.App.Features.Validation.Infrastructure;
using Umpire.App.Plugins.Compilations.Infrastructure;
using Umpire.App.Plugins.Messages;
using Umpire.Definition.Architectures;
using Umpire.Definition.Placements;

namespace Umpire.App.Features.Validation.Slices.Validate;

public sealed class ValidateHandler: CommandHandler<ValidateCommand, Report>
{
    public override async Task<Report> HandleAsync(ValidateCommand command, CancellationToken cancellationToken)
    {
        CSharpCommandLineArguments arguments = await CompilerArguments.ReadAsync(command.Project, cancellationToken);
        CSharpCompilation compilation = CompilationReader.Read(arguments);
        Architecture architecture = ArchitectureLoader.Load(compilation);
        ConceptMap conceptMap = PathStrategy.Map(architecture.Placement(), compilation, arguments.BaseDirectory!);
        Diagnostic[] diagnostics = architecture.RuleBook().Descriptors
            .SelectMany(descriptor => descriptor.Check(conceptMap, compilation))
            .OrderBy(diagnostic => diagnostic.Location.SourceTree?.FilePath, StringComparer.Ordinal)
            .ThenBy(diagnostic => diagnostic.Location.SourceSpan.Start)
            .ToArray();
        return new Report(diagnostics);
    }
}
