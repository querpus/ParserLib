namespace Parser.Ops;
/// <summary>An operation that logs the contents of the provided key.</summary>
public class DebugToStringOperation : Operation
{
  public required string InputKey { get; init; }

  /// <inheritdoc/>
  /// <remarks>This is a debugging operation and does not store data.</remarks>
  protected override void Execute ()
  {
    var data = Data[InputKey];

    if (data is string s)
      Log(MsgClass.Debug, s.ToString(true, true), this);
    else if (data is IEnumerable<object> iobjs)
      iobjs.Foreach(iobj => Log(MsgClass.Debug, iobj.ToString(true, true), this));
    else
      Log(MsgClass.Debug, data?.ToString(true, true), this);

    Status = OpStatus.Pass;
  }

  public override string ToString () => $"DebugToStringOperation Key = \"{InputKey}\"";
}
