namespace ABox.Umpire.App.Plugins.Settings.Domain.Shared;

public abstract class UmpireOptions
{
    public virtual string Section => GetType().Name[..^"Options".Length];
}
