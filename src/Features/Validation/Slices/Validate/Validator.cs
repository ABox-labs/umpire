using System.ComponentModel;
using ABox.Umpire.Architectures.LoadArchitecture;
using ABox.Umpire.Plugins.Settings;

namespace ABox.Umpire.Validation.Validate;

public sealed class Validator
{
    private readonly AppLoader appLoader = new();

    [Description("Checks the app in the folder with the architecture of its .umpireconfig.")]
    public async Task<Report> Validate([Description("The folder of the app. Without it: the current folder.")] string folder = ".", CancellationToken cancellationToken = default)
    {
        try
        {
            return await ValidateAsync(new UmpireConfig(Path.GetFullPath(folder)), cancellationToken);
        }
        catch(SettingsException exception)
        {
            return new Report(exception);
        }
    }

    private async Task<Report> ValidateAsync(UmpireConfig umpireConfig, CancellationToken cancellationToken)
    {
        LoadedApp loadedApp = await appLoader.LoadAsync(umpireConfig, cancellationToken);
        ValidationResult validationResult = new ArchitectureValidator(loadedApp.Architecture, loadedApp.ArchitectureOptions, umpireConfig.Root()).Validate(loadedApp.Solution);
        return new Report(validationResult, umpireConfig.Get<ReportOptions>(), umpireConfig.Root());
    }
}
