namespace Parser.Ops;

[OperationElementName("Initialize")]
public class InitializeOperation : Operation, IValidateOperation
{
  [OperationProperty("initial_var", "Initial Key")]
  public string? InitialKey { get; set; }
  [OperationProperty("key_type", "Key Type")]
  public string? KeyType { get; set; }
  [OperationProperty("value_type", "Value Type")]
  public string? ValueType { get; set; }
  [OperationProperty("type", "Collection Type")]
  public string? Type { get; set; }

  private Type? GetCollectionType ()
  {
    Type key = KeyType switch { "string" => typeof(string), _ => typeof(int) };
    Type value = System.Type.GetType(ValueType ?? SE) ?? typeof(object);
    return Type switch
    {
      "Set" => typeof(HashSet<>).MakeGenericType(value),
      "List" => typeof(List<>).MakeGenericType(value),
      "Collection" => typeof(Collection<>).MakeGenericType(value),
      "Dictionary" => typeof(Dictionary<,>).MakeGenericType(key, value),
      "LinkedList" => typeof(LinkedList<>).MakeGenericType(value),
      _ => null
    };
  }

  public void Validate ()
  {
    if (Type is null || InitialKey.IsEmpty)
      Err.ThrowBadDef("InitializeOperation is not fully defined. 'type' and 'initial_var' must be present and not empty.");
    if (GetCollectionType() is null)
      Err.ThrowBadDef($"Invalid Type ({Type}) on Initalize Operation.");
  }

  protected override void Execute ()
  {
    Validate();

    Type container_type = GetCollectionType()!;

    object? container = container_type.InvokeMember(SE, BindingFlags.CreateInstance, null, null, null, CIIC);
    Status = OpStatus.Pass;
    Data[InitialKey] = container ?? throw Err.ThrowBadDef($"Something went wrong when trying to create a {container_type}.");
  }
}
