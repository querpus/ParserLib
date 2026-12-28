namespace Parser.Ops;

[OperationElementName("ForCount")]
public sealed class ForCountOperation : LoopOperation
{
  [OperationAttributeName("length")]
  [OperationAttributeDefaultValue(DNE)]
  public int Length { get; set; } = DNE;
  [OperationAttributeName("length_var")]
  public string? LengthKey { get; set; }

  protected override IOperation ContinueOp => new ContinueOperation { Target = LoopIndex, Increment = 1, CursorKey = CursorKey };
  protected override IOperation StartLoop => new CheckCountOperation { CursorKey = CursorKey, Target = CurrentIndex };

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
