namespace MiniTest.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public sealed class TestClassAttribute : Attribute
{
   
}

[AttributeUsage(AttributeTargets.Method)]
public sealed class TestMethodAttribute : Attribute
{
   
}

[AttributeUsage(AttributeTargets.Method)]
public sealed class BeforeEachAttribute : Attribute
{
   
}

[AttributeUsage(AttributeTargets.Method)]
public sealed class AfterEachAttribute : Attribute
{
   
}

[AttributeUsage(AttributeTargets.Method)]
public sealed class PriorityAttribute(int priority) : Attribute
{
   public int Priority = priority;
}


[AttributeUsage(AttributeTargets.Method,AllowMultiple = true)]
public sealed class DataRowAttribute(params object?[] objects) : Attribute
{
   public object?[] Objects = objects;
   public string? Description = null;
}

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public sealed class DescriptionAttribute(string description) : Attribute
{
   public string Description = description;
}
