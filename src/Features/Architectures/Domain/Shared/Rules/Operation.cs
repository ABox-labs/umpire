namespace ABox.Umpire.Architectures.Rules;

public sealed record Operation(string Name, Func<IEnumerable<bool>, bool> Holds)
{
    public static Operation And { get; } = new("and", answers => answers.All(answer => answer));

    public static Operation Or { get; } = new("or", answers => answers.Any(answer => answer));

    public static Operation Nor { get; } = new("nor", answers => !answers.Any(answer => answer));

    internal static Operation Limit { get; } = new("limit", answers => answers.All(answer => answer));

    internal string Describe(IEnumerable<string> texts)
    {
        return this == Limit ? string.Join(" ", texts) : $"({string.Join($" {Name} ", texts)})";
    }
}
