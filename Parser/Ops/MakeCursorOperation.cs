namespace Parser.Ops;

[OperationElementName("MakeCursor")]
public class MakeCursorOperation : Operation
{
  [OperationAttributeName("cursor_var")]
  public string? CursorKey { get; set; }

  [OperationAttributeName("content_var")]
  public string? ContentKey { get; set; }
  [OperationAttributeDefaultValue(DNE)]
  [OperationAttributeName("position")]
  public int Position { get; set; } = DNE;

  protected override void Execute ()
  {
    Status = OpStatus.Pass;
    Data[CursorKey] = new CursorData(Parser)
    {
      Index = Position,
      ListKey = ContentKey
    };
  }
}
