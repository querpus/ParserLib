//using Parser.Text.Tokens;

namespace Parser.Ops.Text;

[OperationElementName("Extract")]
public class ExtractOperation : Operation
{
  [AllowNull]
  [OperationAttributeName("pattern")]
  public string Pattern { get; set; }
  /// <summary>The input key.</summary>
  [OperationAttributeName("input_var")]
  [AllowNull]
  public string InputKey { get; set; }
  /// <summary>The output key,</summary>
  [OperationAttributeName("output_var")]
  [AllowNull]
  public string OutputKey { get; set; }
  [OperationAttributeName("extracted_var")]
  [AllowNull]
  public string ExtractedKey { get; set; }

  protected override void Execute ()
  {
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
