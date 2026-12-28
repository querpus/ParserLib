namespace Parser.Ops.Meta;

[AttributeUsage(AttributeTargets.Property)]
public sealed class OperationAttributeNameAttribute (string attributeName) : Attribute
{
  public string AttributeName { get; init; } = attributeName;
}

/// <summary>This attribute designates a value as default, so that it is not serialized if it is equal to this value or <see langword="null"/>.</summary>
/// <param name="default_value">The value that the serializer will interpret as not needing to be serialized.</param>
[AttributeUsage(AttributeTargets.Property)]
public sealed class OperationAttributeDefaultValueAttribute (object? default_value) : Attribute
{
  public object? DefaultValue { get; init; } = default_value;
}
