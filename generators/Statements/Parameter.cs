namespace ABox.Umpire.Generators.Statements;

internal sealed class Parameter(string type, string name, string value = "")
{
    public bool IsType => type is "System.Type" or "Type";

    public string Name => name;

    public string Declaration => value.Length == 0 ? $"{type} {name}" : $"{type} {name} = {value}";
}
