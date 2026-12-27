namespace Parser.Ops;

/// <summary>A Jump operation. One of the target properties must be set.</summary>
/// <remarks>You cannot end the strategy by jumping to target index -1.</remarks>
[OperationElementName("Jump")]
public class JumpOperation : Operation, IValidateOperation
{
  [OperationAttributeDefaultValue(DNE)]
  [OperationAttributeName("target")]
  public int TargetIndex { get; set; } = DNE;
  [OperationAttributeName("target_var")]
  public string? TargetIndexVar { get; set; }
  [OperationAttributeName("name")]
  public string? TargetLabel { get; set; }

  public void Validate ()
  {
    if (TargetIndex == DNE && TargetIndexVar.IsEmpty && TargetLabel.IsEmpty)
    {
      Err.ThrowBadDef("Jump operation requires one of the target properties to be set.");
    }
  }

  protected override void Execute ()
  {
    int index = TargetIndex;

    if (TargetLabel.IsNotEmpty)
    {
      index = Parser.Labels[TargetLabel];
    }
    else if (TargetIndexVar.IsNotEmpty)
    {
      index = (int) Data[TargetIndexVar, DNE];
    }

    if (index == DNE)
    {
      Err.ThrowBadDef("Required property not set.");
    }

    Parser.SetNextOperationIndex(index);
    Status = OpStatus.Pass;
  }
}
