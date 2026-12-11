namespace Parser.Ops.Text;

[OperationElementName("Trim")]
public class TrimOperation : Operation
{
  [AllowNull]
  [OperationAttributeName("input_var")]
  public string InputKey { get; set; }
  [AllowNull]
  [OperationAttributeName("output_var")]
  public string OutputKey { get; set; }
  protected override void Execute ()
  {
    Status = OpStatus.Pass;
    Data[OutputKey] = Data[InputKey] switch
    {
      string s => s.Trim(),
      IEnumerable<string> ien => ien.Select(x => x.Trim()),
      _ => Data[InputKey]
    };

    if (Data[InputKey] is not string and not IEnumerable<string>)
      throw Err.ThrowBadInput("string or IEnumerable<string>", Data[InputKey].TypeName);
  }
}
