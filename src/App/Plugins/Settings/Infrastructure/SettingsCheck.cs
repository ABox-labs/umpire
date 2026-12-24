using System.ComponentModel;
using ABox.Umpire.App.Plugins.Settings.Domain.Shared;

namespace ABox.Umpire.App.Plugins.Settings.Infrastructure;

internal sealed class SettingsCheck(IReadOnlyDictionary<string, SettingKey> settingKeys)
{
    public void Check(Setting setting)
    {
        if(!settingKeys.TryGetValue(setting.Key, out SettingKey? settingKey))
        {
            throw Exception(setting, $"unknown key '{setting.Key}'. Nearest key: '{new NearestKey(settingKeys.Keys).To(setting.Key)}'.");
        }
        TypeConverter typeConverter = TypeDescriptor.GetConverter(settingKey.Type);
        if(!IsValid(setting.Value, typeConverter))
        {
            throw Exception(setting, $"bad value '{setting.Value}' for key '{setting.Key}'. Valid values: {Values(settingKey.Type, typeConverter)}.");
        }
    }

    private SettingsException Exception(Setting setting, string message)
    {
        return new SettingsException($"{setting.File}({setting.Line}): {message}");
    }

    private bool IsValid(string value, TypeConverter typeConverter)
    {
        return typeConverter.GetStandardValuesSupported()
            ? StandardValues(typeConverter).Contains(value, StringComparer.OrdinalIgnoreCase)
            : typeConverter.IsValid(value);
    }

    private string Values(Type type, TypeConverter typeConverter)
    {
        return typeConverter.GetStandardValuesSupported() ? string.Join(", ", StandardValues(typeConverter)) : type.Name;
    }

    private IEnumerable<string> StandardValues(TypeConverter typeConverter)
    {
        return typeConverter.GetStandardValues()!.Cast<object>().Select(value => value.ToString()!.ToLowerInvariant());
    }
}
