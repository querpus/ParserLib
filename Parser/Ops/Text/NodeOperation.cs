namespace Parser.Ops.Text;

/// <summary>Generates nodes from tokens.</summary>
public class NodeOperation : Operation
{
  public required string InputKey { get; init; }
  public required string OutputKey { get; init; }

  protected override void Execute ()
  {
    if (Data[InputKey] is IEnumerable<IToken> input)
    {
      if (input[0] is CaptureToken && Spec.NodeRuleSet is not null)
      {
        CaptureTokenProcessor proc = new(input, Spec.NodeRuleSet);
        proc.Process();
        Data[OutputKey] = proc.Context?.Nodes ?? [];
        Status = OpStatus.Pass;
      }
      else
      {
        throw Err.NotSupported("Error: Non-CaptureTokens are not supported.");
      }
    }
    else
    {
      throw Err.ThrowBadInput("string", Data[InputKey].TypeName);
    }
  }
}
