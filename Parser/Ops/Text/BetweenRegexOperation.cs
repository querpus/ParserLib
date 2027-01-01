//using Parser.Text.Tokens;

namespace Parser.Ops.Text;

[OperationElementName("BetweenRegex")]
public class BetweenRegexOperation : Operation
{
  protected RxS Assembled => new(@$"({Prefix})(?<keep>[\s\S]*?)({Suffix})");
  protected Regex OpRegex => new(Assembled, ROEC | Spec.RxOpt);
  [SS("Regex")]
  [OperationProperty("prefix", "Prefix Regex")]
  public string? Prefix { get; set; }
  [SS("Regex")]
  [OperationProperty("suffix", "Suffix Regex")]
  public string? Suffix { get; set; }
  [OperationProperty("input_var", "Input Key")]
  public string? InputKey { get; set; }
  [OperationProperty("output_var", "Output Key")]
  public string? OutputKey { get; set; }
  private Collection<string> DoTask (string input) =>
    [.. from item in OpRegex.Matches(input) select item.Groups["keep"].Value];
  protected override void Execute ()
  {
    Data[OutputKey] =
      Data[InputKey] is string s ?
        DoTask(s) :
      Data[InputKey] is IEnumerable<string> list ?
        list.Select(DoTask) :
      throw Err.ThrowBadInput("string or IEnumerable<string>", Data[InputKey].TypeName);

    Status = OpStatus.Pass;
  }
}
