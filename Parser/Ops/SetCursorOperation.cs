namespace Parser.Ops;

[OperationElementName("SetCursorPos")]
public sealed class SetCursorOperation () : Operation, IValidateOperation
{
  #region Serialized Properties
  [OperationProperty("cursor_var", "Cursor Key")]
  public string? CursorKey { get; set; }

  [OperationProperty("position", "Postion Index", DNE)]
  public int Position { get; set; } = DNE;

  [OperationProperty("position_var", "Position Key")]
  public string? PositionKey { get; set; }
  #endregion

  [MemberNotNull(nameof(CursorKey))]
  public void Validate ()
  {
    if (CursorKey is null)
      Err.ThrowBadDef("CursorKey was not defined in SetCursorOperation.");

    if (PositionKey is null && Position == DNE)
      Err.ThrowBadDef("Position or PositionKey was not defined in SetCursorOperation.");
  }

  protected override void Execute ()
  {
    Validate();
    CursorData cursor = Data.GetCursorByKey(CursorKey);
    if (Position == DNE)
    {
      if (Data[PositionKey] is int i)
      {
        cursor.Index = i;
      }
    }
    else
    {
      cursor.Index = Position;
    }
  }
}
