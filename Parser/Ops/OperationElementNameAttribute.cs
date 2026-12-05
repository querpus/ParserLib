namespace Parser.Ops;

[AttributeUsage(AttributeTargets.Class)]
public sealed class OperationElementNameAttribute (string elementName) : Attribute
{
  public string ElementName { get; } = elementName;
}
