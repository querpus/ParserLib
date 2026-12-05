using Parser.Nodes;

namespace Parser.Ops.Text;

/// <summary>Tokenizes a string or list of strings.</summary>
[OperationElementName("Tokenize")]
public class TokenizeOperation : Operation
{
  public Collection<TokenRule> AdditionalRules { get; init; } = [];
  [OperationAttribute("input_var")]
  public required string InputKey { get; init; }
  [OperationAttribute("output_var")]
  public required string OutputKey { get; init; }
  [OperationAttribute("tokenizer")]
  public string? Tokenizer { get; init; }

  protected override void Execute ()
  {
    if (Data[InputKey] is string input)
    {
      if (Tokenizer.Like(["xparser", "tokenfactory"]) || Tokenizer is null)
      {
        TokenFactory factory = new(Spec, AdditionalRules);
        Data[OutputKey] = factory.Tokenize(input);
      }
      else if (Tokenizer.Like(["capture", "cap", "capturetokenizer"]))
      {
        CaptureTokenizer ctokenizer = new() { Rules = Spec };
        Data[OutputKey] = ctokenizer.Tokenize(input);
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
