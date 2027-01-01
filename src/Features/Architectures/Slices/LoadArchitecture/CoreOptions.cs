using ABox.Umpire.Plugins.Settings;

namespace ABox.Umpire.Architectures.LoadArchitecture;

internal sealed class CoreOptions: UmpireOptions
{
    public override string Section => string.Empty;

    public string? Architecture
    {
        get; set;
    }
}
