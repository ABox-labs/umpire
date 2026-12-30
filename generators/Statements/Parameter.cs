namespace ABox.Umpire.Generators.Statements;

internal sealed class Parameter(string type, string name, string value = "", string property = "")
{
    public bool IsType => type is "System.Type" or "Type";

    public string Name => name;

    public string Argument(string argument)
    {
        return property.Length == 0 ? argument : $"{property} = {argument}";
    }

    public string Declaration => value.Length == 0 ? $"{type} {name}" : $"{type} {name} = {value}";
}
