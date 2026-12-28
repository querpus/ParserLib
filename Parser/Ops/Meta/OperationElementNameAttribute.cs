namespace Parser.Ops.Meta;

[AttributeUsage(AttributeTargets.Class)]
public sealed class OperationElementNameAttribute (string elementName) : Attribute
{
  public string ElementName { get; } = elementName;
}
