namespace Parser.Ops.Text;

/// <summary>Generates nodes from tokens.</summary>
[OperationElementName("MakeNodes")]
public class NodeOperation : Operation
{
  /// <summary>The input key.</summary>
  [OperationProperty("input_var", "input Key")]
  public string? InputKey { get; set; }
  /// <summary>The output key,</summary>
  [OperationProperty("output_var", "output Key")]
  public string? OutputKey { get; set; }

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
      throw Err.ThrowBadInput("IEnumerable<IToken>", Data[InputKey].TypeName);
    }
  }
}
