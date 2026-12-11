namespace Parser.Ops;

/// <summary>A label that can be referenced from a jump statement.</summary>
[OperationElementName("Label")]
public sealed class OperationLabel : Operation, IPlaceholderOperation
{
  /// <summary>The name of this label.</summary>
  [OperationAttributeName("name")]
  [AllowNull]
  public string Name { get; set; }
  public override bool NoExecution => true;

  public void CheckUnpacked ()
  {
    if (string.IsNullOrEmpty(Name.Trim()))
    {
      Err.ThrowUnpacked("Name is null or empty.");
    }
  }

  public int Unpack ([NotNull] Collection<IOperation> operations, int index, out Action<XParser>? action)
  {
    action = (parser_ref) => parser_ref.Labels.Add(Name, index);
    return operations.Count;
  }
}
