using System.Reflection;
using ABox.Composition;
using ABox.Types.Scan;
using ABox.Types.Scan.Implementations;
using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Engine;
using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Models;
using ABox.Umpire.Architectures.Sentences;
using ABox.Umpire.Architectures.Walk;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Umpire.Architectures.Map;

internal sealed class ModelRoot: CompositionRoot
{
    public ModelRoot(Solution solution, AppLayout appLayout, AppFolder appFolder, IEnumerable<Assembly> assemblies)
    {
        TypesOf typesOf = new(new TypeScope(assemblies, [], []));
        Configure(context =>
        {
            context.Scoped(_ => solution);
            context.Scoped(_ => appLayout);
            context.Scoped(_ => appFolder);
            context.Scoped<AppModel>();
            context.Scoped<SentenceWriter>();
            context.Scoped<FindingComposer>();
            foreach(ServiceImplementation query in typesOf.Of(typeof(IQuery<>)))
            {
                Type model = typeof(Model<>).MakeGenericType(query.Service.GetGenericArguments());
                context.Services.AddScoped(query.Service, query.Implementation);
                context.Services.AddScoped(model);
                context.Services.AddScoped(services => (IModelSource)services.GetRequiredService(model));
            }
            foreach(ServiceImplementation service in new[] { typeof(ConnectionKind), typeof(RelationTrait), typeof(EngineRule), typeof(FindingWriter) }.SelectMany(typesOf.Of))
            {
                context.Services.AddScoped(service.Service, service.Implementation);
            }
        });
    }
}
