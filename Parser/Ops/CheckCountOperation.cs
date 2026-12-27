namespace Parser.Ops;

[OperationElementName("CheckCount")]
public sealed class CheckCountOperation : Operation
{
  [OperationAttributeName("target")]
  [OperationAttributeDefaultValue(DNE)]
  public int Target { get; set; } = DNE;
  [OperationAttributeName("cursor_var")]
  public string? CursorKey { get; set; }

  public CheckCountOperation (string cursor_key, int break_target)
  {
    Target = break_target;
    CursorKey = cursor_key;
  }
  public CheckCountOperation () { }

  protected override void Execute ()
  {
    if (CursorKey is null)
      Err.ThrowBadDef("CheckCountOperation had a null CursorKey.");

    if (Data.GetCursorByKey(CursorKey).AtEnd)
    {
      Parser.SetNextOperationIndex(Target);
      _ = Data.Remove(CursorKey);
      Status = OpStatus.LoopBreak;
    }
    else
    {
      Status = OpStatus.ConditionPass;
    }
  }

  public override string ToString () => $"CheckCountOperation {{ CursorKey = {CursorKey}, Target = {Target} }}";
}
