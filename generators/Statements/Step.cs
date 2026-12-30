namespace ABox.Umpire.Generators.Statements;

internal sealed class Step(string owner, string returns, string name)
{
    private const string TypeForm = "typeof(T)";
    private readonly bool isExtension = owner.Contains("<");

    public string Parameters { get; set; } = "Trait<TypeContext>? trait = null";

    public string Arguments { get; set; } = "trait";

    public string WriteBoth(string body)
    {
        return Class($"{Method(name, "System.Type type", body)}\n\n{Method($"{name}<T>", string.Empty, $"{Receiver}.{name}({Join(TypeForm, Arguments)})")}");
    }

    public string WriteFolder(string body)
    {
        return Class(Method($"{name}<T>", string.Empty, body, " where T : Concept"));
    }

    public string WriteOne(string body)
    {
        return Class(Method(name, string.Empty, body));
    }

    private string Receiver => isExtension ? "step" : "this";

    private string Class(string methods)
    {
        string kind = isExtension ? $"static class {name}Step" : $"sealed partial class {owner}";
        return $$"""
            namespace ABox.Umpire.Architectures.{{(owner.StartsWith("Place", StringComparison.Ordinal) ? "Placements" : "Relations")}}.Steps
            {
                public {{kind}}
                {
            {{methods}}
                }
            }
            """;
    }

    private string Method(string signature, string type, string body, string constraint = "")
    {
        string modifiers = isExtension ? "public static" : "public";
        string parameters = Join(isExtension ? $"this {owner} step" : string.Empty, type, Parameters);
        string statement = returns == "void" ? body : $"return {body}";
        return $$"""
                    {{modifiers}} {{returns}} {{signature}}({{parameters}}){{constraint}}
                    {
                        {{statement}};
                    }
            """;
    }

    private string Join(params string[] parts)
    {
        return string.Join(", ", parts.Where(part => part.Length > 0));
    }
}
