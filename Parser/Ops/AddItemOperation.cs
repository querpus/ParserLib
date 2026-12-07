namespace Parser.Ops;

public class AddItemOperation : Operation, IPlaceholderOperation
{
  public required string ListKey { get; init; }
  /// <summary>A dictionary of property names and data keys to pull their value from.</summary>
  public Dictionary<string, string> ParameterKeys { get; init; } = [];
  public required string Type { get; init; }
  [NotNull]
  protected Type? ObjType { get; set; }

  public void CheckUnpacked ()
  {
    if (ObjType is null)
      Err.ThrowUnpacked($"AddItemOperation failed to load type '{Type}'.");
  }
  public int Unpack ([NotNull] Collection<IOperation> operations, int index, out Action<XParser>? action)
  {
    action = null;

    ObjType = System.Type.GetType(Type);
    ObjType ??= System.Type.GetType("Parser." + Type);

    if (ObjType is null)
    {
      _ = Err.ThrowBadDef("Object " + Type + " not found.");
    }

    return operations.Count;
  }

  protected override void Execute ()
  {
    Dictionary<string, object> values = [.. ParameterKeys.Select(kvp => new KeyValuePair<string, object>(kvp.Key, Data[kvp.Value]))];

    object? created = ObjType.GetConstructor([typeof(Dictionary<string, object>)])?.Invoke([.. values.Values]);

    if (Data[ListKey] is IList<object> il && created is not null)
      il.Add(created);
    else
      throw Err.ThrowBadResult("ListKey was not an IList");
  }
}
