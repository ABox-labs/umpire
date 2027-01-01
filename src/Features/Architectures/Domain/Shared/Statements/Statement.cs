namespace ABox.Umpire.Architectures.Statements;

internal sealed record Statement(string Text, Type? Author)
{
    public override string ToString()
    {
        return Author is null ? Text : $"{Text} in {Author.Name}";
    }
}
