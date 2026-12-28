using ABox.Umpire.Plugins.Settings;

namespace ABox.Umpire.Compilations;

internal sealed class BuildOptions: UmpireOptions
{
    public bool IgnoreErrors
    {
        get; set;
    }
}
