using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Umpire.App.Features.Compilations.Infrastructure.Generators;

internal sealed class AdditionalFile(string path): AdditionalText
{
    public override string Path => path;

    public override SourceText GetText(CancellationToken cancellationToken = default)
    {
        return SourceText.From(File.ReadAllText(path));
    }
}
