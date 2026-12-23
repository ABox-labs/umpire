namespace ABox.Umpire.App.Plugins.Settings.Infrastructure;

internal sealed record Setting(string Key, string Value, string File, int Line);
