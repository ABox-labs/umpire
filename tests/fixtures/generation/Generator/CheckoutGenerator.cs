using Microsoft.CodeAnalysis;

namespace Generator;

[Generator]
public sealed class CheckoutGenerator: IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(Add);
    }

    private void Add(IncrementalGeneratorPostInitializationContext context)
    {
        context.AddSource("Checkout.g.cs", "namespace App.Feature;\n\npublic sealed partial class Checkout\n{\n    public App.Storage.OrderStore OrderStore { get; } = new App.Storage.OrderStore();\n}\n");
    }
}
