using System.Diagnostics;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Rules;

internal sealed record Statement(string Text, Type Author)
{
    public static Type Writer()
    {
        return new StackTrace().GetFrames()
            .Select(frame => frame.GetMethod()?.DeclaringType)
            .OfType<Type>()
            .First(type => type.Assembly != typeof(Statement).Assembly)
            .Outermost();
    }

    public override string ToString()
    {
        return $"{Text} in {Author.Title()}";
    }
}
