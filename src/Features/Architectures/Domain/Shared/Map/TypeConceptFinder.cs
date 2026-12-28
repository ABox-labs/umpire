using System.Reflection;

namespace ABox.Umpire.Architectures.Placements;

internal sealed class TypeConceptFinder(Type architecture)
{
    public IEnumerable<Concept> Find()
    {
        return Assemblies().Distinct()
            .SelectMany(Types)
            .Where(type => !type.IsAbstract && type.IsSubclassOf(typeof(Concept)) && type.RealType() is not null)
            .Select(type => (Concept)Activator.CreateInstance(type)!);
    }

    private IEnumerable<Assembly> Assemblies()
    {
        for(Type type = architecture; type != typeof(Architecture); type = type.BaseType!)
        {
            yield return type.Assembly;
        }
    }

    private IEnumerable<Type> Types(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch(ReflectionTypeLoadException exception)
        {
            return exception.Types.OfType<Type>();
        }
    }
}
