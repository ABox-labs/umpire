using Umpire.App.Plugins.Settings.Domain.Shared;

namespace Umpire.App.Features.Compilations.Domain.Shared;

public sealed class BuildOptions: UmpireOptions
{
    public bool IgnoreErrors
    {
        get; set;
    }
}
