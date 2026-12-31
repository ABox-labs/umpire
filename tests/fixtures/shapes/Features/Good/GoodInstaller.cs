using ABox.Composition.Installers;
using Microsoft.Extensions.DependencyInjection;
namespace Shapes.Features.Good;
public sealed class Clock;
public sealed class Cart(Clock clock) { public Clock Clock => clock; }
public static class CartExtensions { public static void AddCart(this InstallContext context) { context.Scoped<Cart>(); } }
public sealed class GoodInstaller: Installer
{
    protected override void Install(InstallContext context)
    {
        context.Scoped<Clock>();
        context.AddCart();
        context.Services.AddHttpClient();
    }
}
