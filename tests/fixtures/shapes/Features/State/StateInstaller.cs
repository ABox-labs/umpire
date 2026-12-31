using ABox.Composition.Installers;
namespace Shapes.Features.State;
public sealed class Store;
public sealed class StateInstaller(string path): Installer
{
    private readonly int size = 3;
    public string Path { get; } = path;
    protected override void Install(InstallContext context) { Add(context); }
    private void Add(InstallContext context) { context.Single<Store>(); _ = size; }
}
