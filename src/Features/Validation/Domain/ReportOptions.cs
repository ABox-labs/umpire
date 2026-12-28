using ABox.Umpire.Plugins.Settings;

namespace ABox.Umpire.Validation;

internal sealed class ReportOptions: UmpireOptions
{
    public bool WarningsAsErrors
    {
        get; set;
    }
}
