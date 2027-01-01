//using Parser.Text.Tokens;

namespace Parser.Ops.Text;

[OperationElementName("Extract")]
public class ExtractOperation : Operation, IValidateOperation
{
  [OperationProperty("pattern", "Pattern")]
  public string? Pattern { get; set; }
  /// <summary>The input key.</summary>
  [OperationProperty("input_var", "Input Key")]
  public string? InputKey { get; set; }
  /// <summary>The output key,</summary>
  [OperationProperty("output_var", "Output Key")]
  public string? OutputKey { get; set; }
  [OperationProperty("extracted_var", "Extracted Key")]
  public string? ExtractedKey { get; set; }

  [MemberNotNull(nameof(Pattern))]
  public void Validate ()
  {
    if (Pattern.IsEmpty)
      throw new OperationException("ExtractOperation: Pattern is null or empty.");
  }

  protected override void Execute ()
  {
    Validate();

    Collection<string> extracted = [];

    string extract (string input)
    {
      foreach (Match match in Regex.Matches(input, Pattern))
      {
        extracted.Add(match.Value);
        input = input.Remove(match.Index, match.Length);
      }

      return input;
    }

    if (Data[InputKey] is string s)
    {
      Data[OutputKey] = extract(s);
    }
    else if (Data[InputKey] is IEnumerable<string> list)
    {
      Collection<string> modded_values = [];
      foreach (string item in list)
      {
        modded_values.Add(extract(item));
      }
      Data[OutputKey] = modded_values;
    }
    else
    {
      throw Err.ThrowBadInput("string or IEnumerable<string>", Data[InputKey].TypeName);
    }

    Data[ExtractedKey] = extracted;
    Status = OpStatus.Pass;
  }
}
