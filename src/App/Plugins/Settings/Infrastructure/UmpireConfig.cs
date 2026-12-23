using System.Collections.Immutable;
using ABox.Umpire.App.Plugins.Settings.Domain.Shared;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Configuration;

namespace ABox.Umpire.App.Plugins.Settings.Infrastructure;

public sealed class UmpireConfig(string folder)
{
    private const string FileName = ".umpireconfig";
    private const string Prefix = "umpire.";
    private IConfiguration? configuration;
    private string[]? paths;

    public string Root()
    {
        return Path.GetDirectoryName(Paths()[0])!;
    }

    public T Get<T>() where T : UmpireOptions, new()
    {
        configuration ??= Read();
        T options = new();
        (options.Section.Length == 0 ? configuration : configuration.GetSection(options.Section)).Bind(options);
        return options;
    }

    private IConfiguration Read()
    {
        IReadOnlyDictionary<string, SettingKey> settingKeys = new SettingKeys(Prefix).Read();
        Check(settingKeys);
        IEnumerable<KeyValuePair<string, string?>> values = Values()
            .Where(value => value.Key.StartsWith(Prefix, StringComparison.Ordinal))
            .Select(value => new KeyValuePair<string, string?>(settingKeys[value.Key].Path, value.Value));
        return new ConfigurationBuilder().AddInMemoryCollection(values).Build();
    }

    private void Check(IReadOnlyDictionary<string, SettingKey> settingKeys)
    {
        SettingsCheck settingsCheck = new(settingKeys);
        foreach(Setting setting in Paths().Reverse().SelectMany(Settings))
        {
            settingsCheck.Check(setting);
        }
    }

    private ImmutableDictionary<string, string> Values()
    {
        AnalyzerConfig[] files = Paths().Select(path => AnalyzerConfig.Parse(File.ReadAllText(path), path)).ToArray();
        return AnalyzerConfigSet.Create(files).GetOptionsForSourcePath(Path.Combine(folder, FileName)).AnalyzerOptions;
    }

    private IEnumerable<Setting> Settings(string path)
    {
        string[] lines = File.ReadAllLines(path);
        for(int index = 0; index < lines.Length; index++)
        {
            string[] parts = lines[index].Split('=', 2, StringSplitOptions.TrimEntries);
            string key = parts[0].ToLowerInvariant();
            if(parts.Length == 2 && key.StartsWith(Prefix, StringComparison.Ordinal))
            {
                yield return new Setting(key, parts[1], path, index + 1);
            }
        }
    }

    private string[] Paths()
    {
        paths ??= Files().ToArray();
        if(paths.Length == 0)
        {
            throw new SettingsException($"No {FileName} found from {folder} up to the repository root.");
        }
        return paths;
    }

    private IEnumerable<string> Files()
    {
        for(DirectoryInfo? directory = new(folder); directory is not null; directory = directory.Parent)
        {
            string path = Path.Combine(directory.FullName, FileName);
            if(File.Exists(path))
            {
                yield return path;
            }
            if(Path.Exists(Path.Combine(directory.FullName, ".git")))
            {
                yield break;
            }
        }
    }
}
