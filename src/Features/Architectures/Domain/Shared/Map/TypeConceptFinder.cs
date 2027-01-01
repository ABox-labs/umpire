using System.Reflection;
using ABox.Types.Scan;
using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Map;

internal sealed class TypeConceptFinder(IEnumerable<Assembly> assemblies)
{
    public IEnumerable<ConceptBase> Find()
    {
        return new TypesOf(new TypeScope(assemblies, [], [])).Of(typeof(IConceptResolver))
            .Select(concept => concept.Implementation)
            .Where(type => type != typeof(NamedType))
            .Select(type => (ConceptBase)Activator.CreateInstance(type)!);
    }
}
