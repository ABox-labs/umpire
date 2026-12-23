using System.ComponentModel;
using System.Reflection;
using ABox.Umpire.App.Plugins.Settings.Domain.Shared;

namespace ABox.Umpire.App.Plugins.Settings.Infrastructure;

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
            ? new SettingKey(prefix + Snake(property.Name), property.Name, type)
            : new SettingKey($"{prefix}{Snake(section)}.{Snake(property.Name)}", $"{section}:{property.Name}", type);
    }

    private string Snake(string name)
    {
        return string.Concat(name.Select((character, index) => char.IsUpper(character) && index > 0 ? "_" + char.ToLowerInvariant(character) : char.ToLowerInvariant(character).ToString()));
    }
}
