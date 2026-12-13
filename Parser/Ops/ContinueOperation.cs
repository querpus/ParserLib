namespace Parser.Ops;

[OperationElementName("Continue")]
public sealed class ContinueOperation : Operation, IEquatable<ContinueOperation>
{
  public int Target { get; set; } = DNE;
  public string CursorKey { get; set; } = SE;
  public int Increment { get; set; }

  public ContinueOperation (int continue_target, int increment, string cursor_key)
  {
    Target = continue_target;
    CursorKey = cursor_key;
    Increment = increment;
  }
  public ContinueOperation () { }

  protected override void Execute ()
  {
    if (Target == -1)
    {
      throw Err.ThrowBadDef("Continue operation not set up.");
    }

    Parser.SetNextOperationIndex(Target);

    if (CursorKey is not null && Increment != 0)
    {
      Data.IncCursorIndex(CursorKey, Increment);
    }

    Status = OpStatus.Pass;
  }

  public bool Equals (ContinueOperation? other) => Target.Equals(other?.Target) && CursorKey.Equals(other?.CursorKey, SCOIC) && Increment.Equals(other?.Increment);
  public override bool Equals (object? obj) => Equals(obj as ContinueOperation);
  public override int GetHashCode () => HashCode.Combine(Target, CursorKey, Increment);
}
