using Umpire.App.Plugins.Settings.Domain.Shared;

namespace Umpire.App.Features.Validation.Domain.Shared;

public sealed class CoreOptions: UmpireOptions
{
    public override string Section => string.Empty;

    public string? Architecture
    {
        get; set;
    }
}
