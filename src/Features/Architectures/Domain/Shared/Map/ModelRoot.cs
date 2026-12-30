using System.Reflection;
using ABox.Composition;
using ABox.Types.Scan;
using ABox.Types.Scan.Implementations;
using ABox.Umpire.Architectures.Connections;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Umpire.Architectures.Map;

internal sealed class ModelRoot: CompositionRoot
{
    public ModelRoot(Solution solution, AppLayout appLayout, IEnumerable<Assembly> assemblies)
    {
        TypeScope typeScope = new(assemblies, [], []);
        Configure(context =>
        {
            context.Scoped(_ => solution);
            context.Scoped(_ => appLayout);
            context.Scoped<ConnectionKind, GenericArgument>();
            context.Services.AddScoped(typeof(Model<>));
            foreach(ServiceImplementation query in new TypesOf(typeScope).Of(typeof(IQuery<>)))
            {
                context.Services.AddScoped(query.Service, query.Implementation);
            }
        });
    }
}
