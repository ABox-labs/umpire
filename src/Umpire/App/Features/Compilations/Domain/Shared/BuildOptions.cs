using ABox.Umpire.App.Plugins.Settings.Domain.Shared;

namespace ABox.Umpire.App.Features.Compilations.Domain.Shared;

public sealed class BuildOptions: UmpireOptions
{
    public bool IgnoreErrors
    {
        get; set;
    }
}
