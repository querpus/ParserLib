namespace Parser.Ops;

[OperationElementName("MakeCursor")]
public class MakeCursorOperation : Operation
{
  [OperationProperty("cursor_var", "Cursor Key")]
  public string? CursorKey { get; set; }
  [OperationProperty("content_var", "Content Key")]
  public string? ContentKey { get; set; }
  [OperationProperty("position", "Starting Index", DNE)]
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
