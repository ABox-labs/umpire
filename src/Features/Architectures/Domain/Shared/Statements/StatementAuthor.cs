using System.Diagnostics;

namespace ABox.Umpire.Architectures.Statements;

internal static class StatementAuthor
{
    public static Type? Find()
    {
        Type? type = new StackTrace().GetFrames()
            .Select(frame => frame.GetMethod()?.DeclaringType)
            .FirstOrDefault(type => type is not null && type.Assembly != typeof(StatementAuthor).Assembly);
        while(type?.DeclaringType is Type outer)
        {
            type = outer;
        }
        return type;
    }
}
