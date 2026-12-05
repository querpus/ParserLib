namespace Parser.Ops;

[AttributeUsage(AttributeTargets.Property)]
public sealed class OperationAttributeAttribute (string attributeName) : Attribute
{
  public string AttributeName { get; } = attributeName;
}
