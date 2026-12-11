//using Parser.Text.Tokens;

namespace Parser.Ops.Text;

[OperationElementName("BetweenRegex")]
public class BetweenRegexOperation : Operation
{
  protected RxS Assembled => new(@$"({Prefix})(?<keep>[\s\S]*?)({Suffix})");
  protected Regex OpRegex => new(Assembled, ROEC | Spec.RxOpt);
  [SS("Regex")]
  [AllowNull]
  [OperationAttributeName("prefix")]
  public string Prefix { get; init; }
  [SS("Regex")]
  [AllowNull]
  [OperationAttributeName("suffix")]
  public string Suffix { get; init; }
  [AllowNull]
  [OperationAttributeName("input_var")]
  public string InputKey { get; init; }
  [AllowNull]
  [OperationAttributeName("output_var")]
  public string OutputKey { get; init; }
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
