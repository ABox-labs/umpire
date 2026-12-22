using Umpire.App.Plugins.Settings.Domain.Shared;

namespace Umpire.App.Features.Validation.Domain.Shared;

public sealed class ReportOptions: UmpireOptions
{
    public bool WarningsAsErrors
    {
        get; set;
    }

    public string? Sarif
    {
        get; set;
    }
}
