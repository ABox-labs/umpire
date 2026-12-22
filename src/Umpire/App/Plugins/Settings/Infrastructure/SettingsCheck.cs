using System.ComponentModel;
using System.Reflection;
using Umpire.App.Plugins.Settings.Domain.Shared;

namespace Umpire.App.Plugins.Settings.Infrastructure;

internal sealed class SettingsCheck(string prefix)
{
    public void Check(IEnumerable<Setting> settings)
    {
        Dictionary<string, Type> keys = Keys();
        foreach(Setting setting in settings)
        {
            if(!keys.TryGetValue(setting.Key, out Type? type))
            {
                string nearest = keys.Keys.MinBy(key => Distance(key, setting.Key))!;
                throw new SettingsException($"{setting.File}({setting.Line}): unknown key '{setting.Key}'. Nearest key: '{nearest}'.");
            }
            TypeConverter typeConverter = TypeDescriptor.GetConverter(type);
            if(!typeConverter.IsValid(setting.Value))
            {
                throw new SettingsException($"{setting.File}({setting.Line}): bad value '{setting.Value}' for key '{setting.Key}'. Valid values: {Values(type, typeConverter)}.");
            }
        }
    }

    private Dictionary<string, Type> Keys()
    {
        return typeof(UmpireOptions).Assembly.GetTypes()
            .Where(type => type.IsSubclassOf(typeof(UmpireOptions)) && !type.IsAbstract)
            .SelectMany(type => Keys((UmpireOptions)Activator.CreateInstance(type)!))
            .ToDictionary(pair => pair.Key, pair => pair.Value);
    }

    private IEnumerable<KeyValuePair<string, Type>> Keys(UmpireOptions umpireOptions)
    {
        string section = umpireOptions.Section.Length == 0 ? prefix : prefix + Snake(umpireOptions.Section) + ".";
        return umpireOptions.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.CanWrite)
            .Select(property => new KeyValuePair<string, Type>(section + Snake(property.Name), Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType));
    }

    private string Values(Type type, TypeConverter typeConverter)
    {
        return typeConverter.GetStandardValuesSupported()
            ? string.Join(", ", typeConverter.GetStandardValues()!.Cast<object>().Select(value => Snake(value.ToString()!)))
            : type.Name;
    }

    private string Snake(string name)
    {
        return string.Concat(name.Select((character, index) => char.IsUpper(character) && index > 0 ? "_" + char.ToLowerInvariant(character) : char.ToLowerInvariant(character).ToString()));
    }

    private int Distance(string left, string right)
    {
        int[] row = Enumerable.Range(0, right.Length + 1).ToArray();
        for(int i = 1; i <= left.Length; i++)
        {
            int diagonal = row[0];
            row[0] = i;
            for(int j = 1; j <= right.Length; j++)
            {
                int above = row[j];
                row[j] = Math.Min(Math.Min(row[j] + 1, row[j - 1] + 1), diagonal + (left[i - 1] == right[j - 1] ? 0 : 1));
                diagonal = above;
            }
        }
        return row[right.Length];
    }
}
