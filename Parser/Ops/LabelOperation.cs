namespace Parser.Ops;

/// <summary>A label that can be referenced from a jump statement.</summary>
[OperationElementName("Label")]
public sealed class LabelOperation : Operation, IPlaceholderOperation
{
  /// <summary>The name of this label.</summary>
  [OperationProperty("name", "Label Name")]
  public string? Name { get; set; }
  public override bool NoExecution => true;

  public void CheckUnpacked ()
  {
    if (string.IsNullOrEmpty(Name?.Trim()))
    {
      Err.ThrowUnpacked("Name is null or empty.");
    }
  }

  public int Unpack ([NotNull] Collection<IOperation> operations, int index, out Action<XParser>? action)
  {
    if (Name is null)
      Err.ThrowUnpacked("Name is null or empty.");

    action = (parser_ref) => parser_ref.Labels.Add(Name, index);
    return operations.Count;
  }
}
