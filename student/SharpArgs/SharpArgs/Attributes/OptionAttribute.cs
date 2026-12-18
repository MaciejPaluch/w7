namespace SharpArgs.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public sealed class OptionAttribute(string id, char @short) : Attribute
{
    public string Id { get; set; } = id;
    public char Short { get; set;} = @short;
    public string? Long { get; set;} = null;
    public string? Default { get; set;} = null;
    public bool Required { get; set;} = true;
    public string? Help { get; set; } = null;
}