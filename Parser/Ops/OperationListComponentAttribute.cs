namespace Parser.Ops;

[AttributeUsage(AttributeTargets.Property)]
public sealed class OperationListComponentAttribute (string elementName, string childElement, string childType) : Attribute
{
  public string ElementName { get; } = elementName;
  public string ChildElement { get; } = childElement;
  public string ChildType { get; } = childType;
}
