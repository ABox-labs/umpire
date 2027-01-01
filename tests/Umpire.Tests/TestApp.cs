using System.Reflection;

namespace ABox.Umpire.Tests;

internal static class TestApp
{
    public static string Path(string name)
    {
        string fixtures = typeof(TestApp).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(attribute => attribute.Key == "Fixtures").Value!;
        return System.IO.Path.GetFullPath(System.IO.Path.Combine(fixtures, name));
    }
}
