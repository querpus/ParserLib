namespace Parser.Ops;

[OperationElementName("Continue")]
public sealed class ContinueOperation : Operation, IEquatable<ContinueOperation>, IValidateOperation
{
  [OperationAttributeDefaultValue(DNE)]
  [OperationAttributeName("target")]
  public int Target { get; set; } = DNE;
  [OperationAttributeName("cursor_var")]
  public string? CursorKey { get; set; }
  [OperationAttributeDefaultValue(0)]
  [OperationAttributeName("increment")]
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
    Validate();

    Parser.SetNextOperationIndex(Target);

    if (CursorKey is not null && Increment != 0)
    {
      Data.IncCursorIndex(CursorKey, Increment);
    }

    Status = OpStatus.Pass;
  }

  public bool Equals (ContinueOperation? other) => Target.Equals(other?.Target) && CursorKey?.Equals(other?.CursorKey, SCOIC) == true && Increment.Equals(other?.Increment);
  public override bool Equals (object? obj) => Equals(obj as ContinueOperation);
  public override int GetHashCode () => HashCode.Combine(Target, CursorKey, Increment);
  public void Validate ()
  {
    if (Target == DNE)
    {
      throw Err.ThrowBadDef("Continue operation not set up.");
    }
  }
}
