namespace Parser.Ops;

/// <summary>Prints a key that implements <see cref="IPrintable"/>.</summary>
/// <remarks>If the key does not implement <see cref="IPrintable"/>, nothing happens, and the operation returns <see cref="OpStatus.Skipped"/>.</remarks>
[OperationElementName("Print")]
public class DebugPrintKeyOperation : Operation
{
  /// <summary>The key to print.</summary>
  [OperationProperty("input_var", "input Key")]
  public string? InputKey { get; set; }
  /// <inheritdoc/>
  /// <remarks>This is a debugging operation and does not store data.</remarks>
  protected override void Execute ()
  {
    if (Data[InputKey] is IPrintable printable)
    {
      printable.Print();
      NewLine();
      Status = OpStatus.Pass;
    }
    else
    {
      Status = OpStatus.Skipped;
    }
  }

  public override string ToString () => $"DebugPrintKeyOperation {{ InputKey = \"{InputKey}\" }}";
}
