using System.Reflection;
using ABox.Types.Scan;

namespace ABox.Umpire.Architectures.Map;

internal sealed class TypeConceptFinder(IEnumerable<Assembly> assemblies)
{
    public IEnumerable<TypeConcept> Find()
    {
        return new TypesOf(new TypeScope(assemblies, [], [])).Of(typeof(TypeConcept))
            .Select(concept => (TypeConcept)Activator.CreateInstance(concept.Implementation)!);
    }
}
