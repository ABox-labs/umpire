using ABox.Umpire.Plugins.Settings;

namespace ABox.Umpire.Validation;

public sealed class CoreOptions: UmpireOptions
{
    public override string Section => string.Empty;

    public string? Architecture
    {
        get; set;
    }
}
