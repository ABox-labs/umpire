using ABox.Umpire.Architectures.Relations.Steps;

namespace AppData.Definition;

public static class NamespaceStep
{
    public static void DeniesNamespace(this ITypeSubject typeSubject, string name)
    {
        typeSubject.Then(new DeniesNamespaceEvaluator(name));
    }
}
