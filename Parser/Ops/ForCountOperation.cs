namespace Parser.Ops;

[OperationElementName("ForCount")]
public sealed class ForCountOperation : LoopOperation
{
  public int Length { get; set; } = -1;
  public string? LengthKey { get; init; }

  protected override IOperation ContinueOp => new ContinueOperation { Target = LoopIndex, Increment = 1, CursorKey = CursorKey };
  protected override IOperation StartLoop => new OperationCheckCount { CursorKey = CursorKey, Target = CurrentIndex };

  protected override void Execute ()
  {
    if (Length == -1)
    {
      Length = (int) Data[LengthKey];
    }

    Data[CursorKey] = new CursorData(Parser, 0, Length);
    Parser.SetNextOperationIndex(LoopIndex);
  }
}
