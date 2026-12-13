namespace Parser.Ops;

[OperationElementName("SetCursor")]
public sealed class SetCursorOperation () : Operation
{
  [AllowNull]
  [OperationAttributeName("cursor_var")]
  public string CursorKey { get; set; }
  [OperationAttributeName("position")]
  public int Position { get; set; } = DNE;
  [OperationAttributeName("position_var")]
  public string? PositionKey { get; set; }

  protected override void Execute ()
  {
    CursorData cursor = Data.GetCursorByKey(CursorKey);
    cursor.Index = Position == -1 ? Data[PositionKey] is int i ? i : 0 : Position;
  }
}

public sealed class SpecProcessOperation () : Operation
{
  public required string InputKey { get; init; }
  public required string OutputKey { get; init; }

  protected override void Execute ()
  {
    Collection<IToken> tokens = Data.TryLoadArray<IToken>(InputKey, out var data) ? [.. data] : [];
    Spec? newSpec = null;
    int eof = tokens.Count;

    for (int pos = 0; pos < eof; pos++)
    {

    }

    Data[OutputKey] = newSpec!;
  }
}
