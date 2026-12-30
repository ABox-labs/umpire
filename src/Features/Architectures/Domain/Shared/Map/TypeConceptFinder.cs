using System.Reflection;
using ABox.Types.Scan;

namespace ABox.Umpire.Architectures.Map;

internal sealed class TypeConceptFinder(IEnumerable<Assembly> assemblies)
{
    public IEnumerable<Concept> Find()
    {
        return new TypesOf(new TypeScope(assemblies, [], [])).Of(typeof(Concept))
            .Select(concept => concept.Implementation)
            .Where(type => type.RealType() is not null)
            .Select(type => (Concept)Activator.CreateInstance(type)!);
    }
}
