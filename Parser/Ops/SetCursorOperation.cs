namespace Parser.Ops;

[OperationElementName("SetCursor")]
public sealed class SetCursorOperation () : Operation, IValidateOperation
{
  #region Serialized Properties
  [OperationAttributeName("cursor_var")]
  public string? CursorKey { get; set; }

  [OperationAttributeName("position")]
  public int Position { get; set; } = DNE;

  [OperationAttributeName("position_var")]
  public string? PositionKey { get; set; }
  #endregion

  [MemberNotNull(nameof(CursorKey))]
  public void Validate ()
  {
    if (CursorKey is null)
      Err.ThrowBadDef("CursorKey was not defined in SetCursorOperation.");
  }

  protected override void Execute ()
  {
    Validate();
    CursorData cursor = Data.GetCursorByKey(CursorKey);
    cursor.Index = Position == -1 ? Data[PositionKey] is int i ? i : 0 : Position;
  }
}
