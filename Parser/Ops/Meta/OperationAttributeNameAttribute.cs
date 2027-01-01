namespace Parser.Ops.Meta;

/// <summary>This attribute defines serialization and display information for the <see cref="IOperation"/> object's properties.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class OperationPropertyAttribute () : Attribute
{
  [SetsRequiredMembers]
  public OperationPropertyAttribute (string attr_name, string disp_name, object? def_value = null) : this()
  {
    AttributeName = attr_name;
    DefaultValue = def_value;
    DisplayName = disp_name;
  }
  public required string AttributeName { get; init; }
  public object? DefaultValue { get; init; }
  public string? DisplayName { get; init; }
}
