namespace Parser.Ops.Text;

[OperationElementName("Encapsulate")]
public class EncapsulateOperation<TParent, TChild> : Operation where TParent : class, ICollection<TChild>, new()
{
  /// <summary>The input key.</summary>
  [OperationProperty("input_var", "input Key")]
  [AllowNull]
  public string InputKey { get; set; }
  /// <summary>The output key,</summary>
  [OperationProperty("output_var", "output Key")]
  [AllowNull]
  public string OutputKey { get; set; }
  protected override void Execute ()
  {
    IEnumerable<TChild> list = [];
    list = Data[InputKey] switch
    {
      IEnumerable<TChild> col => col,
      IDictionary<int, TChild> dic => dic.Select(item => item.Value),
      _ => Err.ThrowBadInput("IEnumerable<TChild> or IDictionary<int,TChild>", Data[InputKey].TypeName)
    };
    TParent parent = new();

    foreach (TChild item in list)
      parent.Add(item);
    Data[OutputKey] = parent;
    Status = OpStatus.Pass;
  }
}
