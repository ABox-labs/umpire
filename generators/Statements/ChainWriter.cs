namespace ABox.Umpire.Generators.Statements;

internal sealed class ChainWriter(string owner, Signature signature, string constraint)
{
    private static readonly string[] operations = ["And", "Or", "Nor"];

    public string Write(Func<string, string> part)
    {
        return string.Join("\n\n", operations.Select(operation => new Step(owner, owner, operation, signature, constraint).Write(arguments => $"Join(Operation.{operation}, {part(arguments)})")));
    }
}
