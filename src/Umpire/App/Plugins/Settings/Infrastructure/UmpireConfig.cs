using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Configuration;
using Umpire.App.Plugins.Settings.Domain.Shared;

namespace Umpire.App.Plugins.Settings.Infrastructure;

public sealed class UmpireConfig(string folder)
{
    private const string FileName = ".umpireconfig";
    private const string Prefix = "umpire.";
    private readonly Dictionary<Type, UmpireOptions> options = new();
    private IConfiguration? configuration;

    public string Root()
    {
        return Path.GetDirectoryName(Paths()[0])!;
    }

    public T Get<T>() where T : UmpireOptions, new()
    {
        if(!options.TryGetValue(typeof(T), out UmpireOptions? value))
        {
            configuration ??= Read();
            T typed = new();
            (typed.Section.Length == 0 ? configuration : configuration.GetSection(typed.Section)).Bind(typed);
            value = typed;
            options[typeof(T)] = value;
        }
        return (T)value;
    }

    private IConfiguration Read()
    {
        string[] paths = Paths();
        new SettingsCheck(Prefix).Check(paths.Reverse().SelectMany(Settings));
        AnalyzerConfig[] files = paths.Select(path => AnalyzerConfig.Parse(File.ReadAllText(path), path)).ToArray();
        IEnumerable<KeyValuePair<string, string?>> values = AnalyzerConfigSet.Create(files)
            .GetOptionsForSourcePath(Path.Combine(folder, FileName))
            .AnalyzerOptions
            .Where(pair => pair.Key.StartsWith(Prefix, StringComparison.Ordinal))
            .Select(pair => new KeyValuePair<string, string?>(pair.Key[Prefix.Length..].Replace("_", string.Empty).Replace('.', ':'), pair.Value));
        return new ConfigurationBuilder().AddInMemoryCollection(values).Build();
    }

    private IEnumerable<Setting> Settings(string path)
    {
        string[] lines = File.ReadAllLines(path);
        for(int index = 0; index < lines.Length; index++)
        {
            string[] parts = lines[index].Split('=', 2, StringSplitOptions.TrimEntries);
            if(parts.Length == 2 && parts[0].StartsWith(Prefix, StringComparison.Ordinal))
            {
                yield return new Setting(parts[0], parts[1], path, index + 1);
            }
        }
    }

    private string[] Paths()
    {
        string[] paths = Files().ToArray();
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
