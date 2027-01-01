namespace Parser.Ops;

[OperationElementName("AddItem")]
public class AddItemOperation : Operation, IPlaceholderOperation, IValidateOperation
{
  [OperationProperty("list_var", "List Key")]
  public string? ListKey { get; set; }
  /// <summary>A dictionary of property names and data keys to pull their value from.</summary>
  [OperationListProperties]
  public IList<ContentProperty> Parameters { get; set; } = [];
  [OperationProperty("type", "Item Type")]
  public string? Type { get; set; }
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

    if (Type is null)
      Err.ThrowUnpacked("AddItemOperation had Object Type not defined.");

    ObjType = System.Type.GetType(Type);
    ObjType ??= System.Type.GetType("Parser." + Type);

    if (ObjType is null)
    {
      _ = Err.ThrowBadDef("Object " + Type + " not found.");
    }

    return operations.Count;
  }

  public void Validate ()
  {
    foreach (ContentProperty cp in Parameters)
    {
      if (!(cp.PropertyName.IsNotEmpty && (cp.Content is not null || cp.ContentKey.IsNotEmpty)))
      {
        Err.ThrowBadDef("Property in AddItemOperation was missing a required attribute.");
      }
    }
  }

  protected override void Execute ()
  {
    Validate();
    Dictionary<string, object> values = [.. Parameters.Select(cp => new KeyValuePair<string, object>(cp.PropertyName, cp.ContentKey is not null ? Data[cp.ContentKey] : cp.Content!))];

    object? created = ObjType.GetConstructor([])?.Invoke([]);

    if (created is null)
    {
      Err.ThrowBadDef($"Type {Type} does not have a parameterless constructor.");
    }

    foreach (KeyValuePair<string, object> prop in values)
    {
      var property = ObjType.GetProperty(prop.Key);
      if (property is null)
        Err.ThrowBadDef($"Property {prop.Key} not found on {Type}.");
      property.SetValue(created, prop.Value);
    }

    if (Data[ListKey] is IList<object> il)
    {
      il.Add(created);
      Status = OpStatus.Pass;
    }
    else
    {
      throw Err.ThrowBadResult("ListKey was not an IList");
    }
  }
}
