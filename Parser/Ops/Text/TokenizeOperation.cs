namespace Parser.Ops.Text;

/// <summary>Tokenizes a string or list of strings.</summary>
[OperationElementName("Tokenize")]
public class TokenizeOperation : Operation
{
  [OperationRuleComponent]
  public Collection<TokenRule> AdditionalRules { get; set; } = [];
  [OperationAttributeName("input_var")]
  public string? InputKey { get; set; }
  [OperationAttributeName("output_var")]
  public string? OutputKey { get; set; }
  [OperationAttributeName("tokenizer")]
  public string? Tokenizer { get; set; }

  protected override void Execute ()
  {
    if (Data[InputKey] is string input)
    {
      if (Tokenizer.Like(["xparser", "tokenfactory"]) || Tokenizer is null)
      {
        TokenFactory factory = new(Spec, AdditionalRules);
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
