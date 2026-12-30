namespace ABox.Umpire.Generators.Statements;

internal sealed class ChainWriter(string owner, Signature signature)
{
    private static readonly string[] operations = ["And", "Or", "Nor"];

    public string Write(Func<string, string> part)
    {
        return string.Join("\n\n", operations.Select(operation => new Step(owner, operation, signature) { Receiver = "step" }.Write(arguments => $"step.Join(Operation.{operation}, {part(arguments)})")));
    }
}
