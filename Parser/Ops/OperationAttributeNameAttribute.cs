namespace Parser.Ops;

[AttributeUsage(AttributeTargets.Property)]
public sealed class OperationAttributeNameAttribute (string attributeName) : Attribute
{
  public string AttributeName { get; init; } = attributeName;
}
