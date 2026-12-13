namespace Parser.Ops;

/// <summary>Use this to mark an operation property to be loaded from XML, that has child elements.</summary>
/// <param name="childElement">The type of elements within this element.</param>
/// <param name="generateType">The <see cref="Type"/> they should generate.</param>
/// <param name="formatType">The type of property parsing to perform (Rule or Property).</param>
[AttributeUsage(AttributeTargets.Property)]
public sealed class OperationListComponentAttribute (string childElement, string generateType, string formatType) : Attribute
{
  /// <summary>The type of elements within this element.</summary>
  public string ChildElement { get; } = childElement;
  /// <summary>The <see cref="Type"/> they should generate.</summary>
  public string GenerateType { get; } = generateType;
  /// <summary>The type of property parsing to perform (Rule or Property).</summary>
  public string FormatType { get; } = formatType;
}
