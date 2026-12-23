namespace Parser.Specification;

[AttributeUsage(AttributeTargets.Property)]
public sealed class SpecElementNameAttribute (string elementName) : Attribute
{
  public string ElementName { get; init; } = elementName;
}
[AttributeUsage(AttributeTargets.Property)]
public sealed class SpecAttributeNameAttribute (string attributeName) : Attribute
{
  public string AttributeName { get; init; } = attributeName;
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public sealed class SpecValueAttribute : Attribute
{
  public object? SpecValue { get; init; }
  public string XMLValue { get; init; } = SE;
}
