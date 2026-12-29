using System.ComponentModel;
using System.Reflection;
using System.Text.Json;

namespace ABox.Umpire.Plugins.Settings;

internal sealed class SettingKeys(string prefix)
{
    public IReadOnlyDictionary<string, SettingKey> Read()
    {
        return typeof(UmpireOptions).Assembly.GetTypes()
            .Where(type => type.IsSubclassOf(typeof(UmpireOptions)) && !type.IsAbstract)
            .Select(type => (UmpireOptions)Activator.CreateInstance(type)!)
            .SelectMany(Keys)
            .ToDictionary(settingKey => settingKey.Key);
    }

    private IEnumerable<SettingKey> Keys(UmpireOptions umpireOptions)
    {
        return umpireOptions.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.CanWrite && TypeDescriptor.GetConverter(property.PropertyType).CanConvertFrom(typeof(string)))
            .Select(property => Key(umpireOptions.Section, property));
    }

    private SettingKey Key(string section, PropertyInfo property)
    {
        Type type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
        return section.Length == 0
            ? new SettingKey(prefix + JsonNamingPolicy.SnakeCaseLower.ConvertName(property.Name), property.Name, type)
            : new SettingKey($"{prefix}{JsonNamingPolicy.SnakeCaseLower.ConvertName(section)}.{JsonNamingPolicy.SnakeCaseLower.ConvertName(property.Name)}", $"{section}:{property.Name}", type);
    }
}
