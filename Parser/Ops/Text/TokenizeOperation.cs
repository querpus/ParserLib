namespace Parser.Ops.Text;

/// <summary>Tokenizes a string or list of strings.</summary>
[OperationElementName("Tokenize")]
public class TokenizeOperation : Operation
{
  [OperationRuleComponent]
  public Collection<TokenRule> AdditionalRules { get; set; } = [];
  [OperationProperty("input_var", "Input Key")]
  public string? InputKey { get; set; }
  [OperationProperty("output_var", "Output Key")]
  public string? OutputKey { get; set; }
  [OperationProperty("tokenizer", "Tokenizer Type")]
  public string? Tokenizer { get; set; }

  private void TokenRuleComplete (object? sender, EventArgs e) => InvokeInterrupt(sender, e);

  protected override void Execute ()
  {
    if (Data[InputKey] is string input)
    {
      if (Tokenizer.Like(["xparser", "tokenfactory"]) || Tokenizer is null)
      {
        TokenFactory factory = new(Spec, AdditionalRules);
        factory.TokenRuleCompleted += TokenRuleComplete;
        //TODO: Add events to TokenFactory for each rule.
        Data[OutputKey] = (ReadOnlyCollection<IToken>) [.. factory.Tokenize(input)];
      }
      else if (Tokenizer.Like(["capture", "cap", "capturetokenizer"]))
      {
        CaptureTokenizer ctokenizer = new() { Rules = Spec };
        Data[OutputKey] = (ReadOnlyCollection<IToken>) ctokenizer.Tokenize(input);
      }
      else if (Tokenizer.Like(["match", "mat", "matchtokenizer"]))
      {
        MatchTokenizer mtokenizer = new() { Rules = Spec };
        Data[OutputKey] = mtokenizer.Tokenize(input);
      }
      else
      {
        throw Err.ThrowBadDef("Invalid value for tokenizer type.");
      }
      Status = OpStatus.Pass;
    }
    else
    {
      throw Err.ThrowBadInput("string", Data[InputKey].TypeName);
    }
  }
}
