// ConfigSectionAttribute.cs (do uzupełnienia – Etap 1)
namespace MiniConfig.Lib;
[AttributeUsage(AttributeTargets.Class)]
public sealed class ConfigSectionAttribute : Attribute
{
    public bool Cached { get; set; }
    public Type SectionType { get; }

    public ConfigSectionAttribute(Type sectionType)
    {
        SectionType = sectionType;
    }
}