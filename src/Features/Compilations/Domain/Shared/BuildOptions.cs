using ABox.Umpire.Plugins.Settings;

namespace ABox.Umpire.Compilations;

public sealed class BuildOptions: UmpireOptions
{
    public bool IgnoreErrors
    {
        get; set;
    }
}
