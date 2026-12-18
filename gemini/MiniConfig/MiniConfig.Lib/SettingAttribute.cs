// SettingAttribute.cs (gotowe)
namespace MiniConfig.Lib;

[AttributeUsage(AttributeTargets.Property)]
public sealed class SettingAttribute(string key) : Attribute
{
    public string Key { get; } = key;
}