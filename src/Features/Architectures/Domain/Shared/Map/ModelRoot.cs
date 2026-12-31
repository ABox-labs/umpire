using System.Reflection;
using ABox.Composition;
using ABox.Types.Scan;
using ABox.Types.Scan.Implementations;
using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Engine;
using ABox.Umpire.Architectures.Models;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Umpire.Architectures.Map;

internal sealed class ModelRoot: CompositionRoot
{
    public ModelRoot(Solution solution, AppLayout appLayout, IEnumerable<Assembly> assemblies)
    {
        TypesOf typesOf = new(new TypeScope(assemblies, [], []));
        Configure(context =>
        {
            context.Scoped(_ => solution);
            context.Scoped(_ => appLayout);
            context.Services.AddScoped(typeof(Model<>));
            foreach(ServiceImplementation service in typesOf.Of(typeof(IQuery<>)).Concat(typesOf.Of(typeof(ConnectionKind))).Concat(typesOf.Of(typeof(EngineRule))))
            {
                context.Services.AddScoped(service.Service, service.Implementation);
            }
        });
    }
}
