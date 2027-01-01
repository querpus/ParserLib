namespace Parser.Ops;

/// <summary>Iterates over the specified key, storing the current item in another key to be accessed.</summary>
[OperationElementName("ForEach")]
public sealed class ForEachOperation : LoopOperation
{
  [OperationProperty("list_var", "List Key")]
  public string? ListKey { get; set; }
  protected override IOperation ContinueOp => new ContinueOperation { Target = LoopIndex, Increment = 1, CursorKey = CursorKey };
  protected override IOperation StartLoop => new CheckCountOperation { CursorKey = CursorKey, Target = CurrentIndex };
  protected override void Execute ()
  {
    Data[CursorKey] = new CursorData(Parser, 0, ListKey);
    Parser.SetNextOperationIndex(LoopIndex);
  }
}
