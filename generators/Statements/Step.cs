namespace ABox.Umpire.Generators.Statements;

internal sealed class Step(string owner, string returns, string name, Signature signature)
{
    public string Constraint { get; set; } = string.Empty;

    public string Write(Func<string, string> body)
    {
        return string.Join("\n\n", Forms(body));
    }

    private IEnumerable<string> Forms(Func<string, string> body)
    {
        if(Constraint.Length == 0)
        {
            yield return Method(name, signature.Parameters, body(signature.Arguments));
        }
        if(signature.TypeParameters.Length > 0)
        {
            yield return Method($"{name}<{signature.TypeParameters}>", signature.OtherParameters, body(signature.TypeArguments));
        }
    }

    private string Method(string step, string parameters, string body)
    {
        return $$"""
                    public static {{returns}} {{step}}(this {{owner}} step{{(parameters.Length == 0 ? string.Empty : $", {parameters}")}}){{Constraint}}
                    {
                        return step.{{body}};
                    }
            """;
    }
}
