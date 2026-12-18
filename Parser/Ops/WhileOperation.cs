namespace Parser.Ops;

[OperationElementName("While")]
public sealed class WhileOperation : LoopOperation
{
  /// <summary>While Condition</summary>
  public required string? Condition { get; init; }
  protected override IOperation ContinueOp => new ContinueOperation { Target = LoopIndex, Increment = 0, CursorKey = CursorKey };
  protected override IOperation StartLoop => Condition is null
        ? throw Err.ThrowBadDef("Condition is null on a while loop")
        : new OperationCheckLoopCondition { Condition = Condition, CursorKey = CursorKey, BreakTarget = CurrentIndex };

  protected override void Execute ()
  {
    Data[CursorKey] = new CursorData(Parser);
    Parser.SetNextOperationIndex(LoopIndex);
  }
}
