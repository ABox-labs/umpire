using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Configuration;
using Umpire.App.Plugins.Settings.Domain.Shared;

namespace Umpire.App.Plugins.Settings.Infrastructure;

public sealed class UmpireConfig(string folder)
{
    private const string FileName = ".umpireconfig";
    private const string Prefix = "umpire.";
    private const string OptionsSuffix = "Options";
    private readonly Dictionary<Type, UmpireOptions> options = new();
    private IConfiguration? configuration;

    public T Get<T>() where T : UmpireOptions, new()
    {
        if(!options.TryGetValue(typeof(T), out UmpireOptions? value))
        {
            configuration ??= Read();
            value = configuration.GetSection(typeof(T).Name[..^OptionsSuffix.Length]).Get<T>() ?? new T();
            options[typeof(T)] = value;
        }
        return (T)value;
    }

    private IConfiguration Read()
    {
        AnalyzerConfig[] files = Files().Select(path => AnalyzerConfig.Parse(File.ReadAllText(path), path)).ToArray();
        if(files.Length == 0)
        {
            throw new FileNotFoundException($"No {FileName} file from {folder} up to the repository root.", FileName);
        }
        IEnumerable<KeyValuePair<string, string?>> values = AnalyzerConfigSet.Create(files)
            .GetOptionsForSourcePath(Path.Combine(folder, FileName))
            .AnalyzerOptions
            .Where(pair => pair.Key.StartsWith(Prefix, StringComparison.Ordinal))
            .Select(pair => new KeyValuePair<string, string?>(pair.Key[Prefix.Length..].Replace("_", string.Empty).Replace('.', ':'), pair.Value));
        return new ConfigurationBuilder().AddInMemoryCollection(values).Build();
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
