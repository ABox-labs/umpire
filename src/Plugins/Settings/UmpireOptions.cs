namespace ABox.Umpire.Plugins.Settings;

public abstract class UmpireOptions
{
    public virtual string Section => GetType().Name[..^"Options".Length];
}
