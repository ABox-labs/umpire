using ABox.Composition.Installers;
using Microsoft.Extensions.DependencyInjection;
namespace Shapes.Features.Raw;
public sealed class Mail(string host) { public string Host => host; }
public sealed class RawInstaller: Installer
{
    protected override void Install(InstallContext context)
    {
        System.IO.File.Delete("x");
        context.Scoped(_ => new Mail("host"));
        context.Services.AddHttpClient("mail").ConfigureHttpClient(client => client.CancelPendingRequests());
        context.Services.AddSingleton<Mail>();
    }
}
