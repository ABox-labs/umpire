namespace Umpire.App.Plugins.Settings.Domain.Shared;

public sealed class RunOptions: UmpireOptions
{
    public override string Section => string.Empty;

    public string? Architecture
    {
        get; set;
    }
}
