namespace Parser.Ops;

/// <summary>This operation ends the operation sequence with a success.</summary>
[OperationElementName("Terminate")]
public sealed class EndOperation : Operation
{
  [OperationAttributeDefaultValue(true)]
  [OperationAttributeName("success")]
  public bool Success { get; set; } = true;

  protected override void Execute ()
  {
    Parser.SetNextOperationIndex(-1);
    Status = !Success ? OpStatus.DefinedFail : OpStatus.EndCommand;
    if (!Success)
      throw new OperationException("Operation failed.");
  }
}
