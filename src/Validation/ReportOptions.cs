using ABox.Umpire.Plugins.Settings;

namespace ABox.Umpire.Validation;

public sealed class ReportOptions: UmpireOptions
{
    public bool WarningsAsErrors
    {
        get; set;
    }
}
