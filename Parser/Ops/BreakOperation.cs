namespace Parser.Ops;

[OperationElementName("Break")]
public sealed class BreakOperation : Operation
{
  /// <summary>Created during parsing as a placeholder until unpacking.</summary>
  public BreakOperation () { }
  public BreakOperation (int breakTarget, string breakCursor)
  {
    Target = breakTarget;
    CursorVar = breakCursor;
  }

  /// <summary>The position to break to.</summary>
  /// <remarks>This will usually be the position after the original loop statement.</remarks>
  [OperationAttributeName("target")]
  [OperationAttributeDefaultValue(DNE)]
  public int Target { get; set; } = DNE;
  /// <summary>The key storing the cursor for the current loop.</summary>
  [OperationAttributeName("cursor_var")]
  public string? CursorVar { get; set; }

  protected override void Execute ()
  {
    Status = OpStatus.LoopBreak;
    Parser.SetNextOperationIndex(Target);
    _ = CursorVar is not null && Data.Remove(CursorVar);
  }
}
