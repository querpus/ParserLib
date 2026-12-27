using Parser.Condition;

namespace Parser.Ops;

/// <summary>This is placed at the start of a while loop.</summary>
public sealed class OperationCheckLoopCondition : Operation, IValidateOperation
{
  [OperationAttributeDefaultValue(DNE)]
  public int BreakTarget { get; set; } = DNE;
  public string? CursorKey { get; set; }
  public string? Condition { get; set; }

  [MemberNotNull(nameof(Condition))]
  public void Validate ()
  {
    if (BreakTarget == DNE)
      Err.ThrowBadDef("Improper usage of CheckLoopCondition. BreakTarget must not be -1.");

    if (Condition is null)
      Err.ThrowBadDef("Must define a condition for CheckLoopCondition.");
  }

  protected override void Execute ()
  {
    Validate();

    var expression = (ParsedExpression) Condition;

    if (expression.Evaluate(Data) is bool b && b)
    {
      Status = OpStatus.ConditionPass;
    }
    else
    {
      Parser.SetNextOperationIndex(BreakTarget);
      _ = Data.Remove(CursorKey);
      Status = OpStatus.ConditionFail;
    }
  }
}
