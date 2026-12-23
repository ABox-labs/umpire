using ABox.Umpire.App.Plugins.Settings.Domain.Shared;

namespace ABox.Umpire.App.Features.Validation.Domain.Shared;

public sealed class ReportOptions: UmpireOptions
{
    public bool WarningsAsErrors
    {
        get; set;
    }
}
