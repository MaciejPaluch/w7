namespace SharpArgs.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public sealed class FlagAttribute(string id, char @short) : Attribute
{
    public string Id { get; set; } = id;
    public char Short { get; set;} = @short;
    public string? Long { get; set;} = null;
    public string? Help { get; set; } = null;
}