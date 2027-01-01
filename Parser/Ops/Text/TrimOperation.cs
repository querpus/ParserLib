namespace Parser.Ops.Text;

[OperationElementName("Trim")]
public class TrimOperation : Operation
{
  [OperationProperty("input_var", "Input Key")]
  public string? InputKey { get; set; }
  [OperationProperty("output_var", "Output Key")]
  public string? OutputKey { get; set; }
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
