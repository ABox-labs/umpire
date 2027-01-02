using System.ComponentModel;
using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.LoadArchitecture;
using ABox.Umpire.Plugins.Settings;

namespace ABox.Umpire.Documentation.Describe;

public sealed class Describer
{
    private readonly AppLoader appLoader = new();

    [Description("Writes the architecture of the app as a Markdown document: its folders, and one sentence for each rule.")]
    public async Task<string> Describe([Description("The folder of the app. Without it: the current folder.")] string folder = ".", CancellationToken cancellationToken = default)
    {
        LoadedApp loadedApp = await appLoader.LoadAsync(new UmpireConfig(Path.GetFullPath(folder)), cancellationToken);
        Definition definition = loadedApp.Architecture.Define(loadedApp.ArchitectureOptions);
        return new RulesDocument(loadedApp.Architecture.GetType().Name, definition, loadedApp.ArchitectureOptions).Write();
    }
}
