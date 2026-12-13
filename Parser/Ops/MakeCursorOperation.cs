namespace Parser.Ops;

[OperationElementName("MakeCursor")]
public class MakeCursorOperation : Operation
{
  [AllowNull]
  [OperationAttributeName("cursor_var")]
  public string CursorKey { get; set; }
  [AllowNull]
  [OperationAttributeName("content_var")]
  public string ContentKey { get; set; }
  [OperationAttributeName("position")]
  public int Position { get; init; }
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
