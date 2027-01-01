#pragma warning disable CA1710 // Rename Parser.Library to end in either 'Dictionary' or 'Collection'

namespace Parser;

public sealed class OperationMetadata
{
  public const string RuleType = "Rule";
  public const string PropertyType = "Property";
  public required string ElementName { get; init; }
  public required Type OperationType { get; init; }
  public required IDictionary<string, AttributeMetadata> Attributes { get; init; }
  public required string? ElementListType { get; init; }
  public required PropertyInfo? ElementList { get; init; }
}

public sealed class AttributeMetadata
{
  public required PropertyInfo PropertyInfo { get; init; }
  public object? DefaultValue { get; init; }
  public string? DisplayName { get; init; }
}
