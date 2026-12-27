#pragma warning disable CA1710 // Rename Parser.Library to end in either 'Dictionary' or 'Collection'

using System.Diagnostics;

using Parser.Inference;
using Parser.Specification;

namespace Parser;

public sealed class Library : IReadOnlyDictionary<string, Spec>, IPrintable, IReadOnlyCollection<Spec>
{
  private readonly Dictionary<string, Spec> _specs = [];
  private readonly Dictionary<string, OperationMetadata> _operations = [];
  private readonly Dictionary<Type, OperationMetadata> _operations_by_type = [];
  /// <summary>The singleton instance of this object.</summary>
  private Dictionary<string, ReadOnlyCollection<InferenceNode>> SpecInferences =>
    [.. _specs.Select(
      item => new KeyValuePair<string, ReadOnlyCollection<InferenceNode>>(item.Key, item.Value.FileInferences)) ?? throw new InvalidOperationException("Library must be initialized.")];
  private static bool Loaded { get; set; }
  public TimeSpan InitTime { get; private set; }
  public Spec this[string key] { get => _specs[key.ToLower(CIIC)]; set => _specs[key.ToLower(CIIC)] = value; }
  public Spec? Lookup (string? name) => name is not null && TryGetValue(name, out Spec? spec) ? spec : null;
  public OperationMetadata? LookupOperation (Type? type) => type is not null ? _operations_by_type.GetValueOrDefault(type) : null;
  public OperationMetadata? LookupOperation (IOperation? operation)
  {
    if (operation is null)
      return null;

    Type optype = operation.GetType();

    bool exists = _operations_by_type.ContainsKey(optype);

    if (exists)
    {
      return _operations_by_type[optype];
    }
    else
    {
      return null;
    }
  }

  public OperationMetadata? LookupOperation (string? name) => name is not null ? _operations.GetValueOrDefault(name) : null;
  public Spec LookupOrDefault (string? name)
  {
    if (name is null)
    {
      Log(MsgClass.Error, "Tried to lookup name of null.", this);
      throw new SpecNotDefinedException("Tried to lookup name of null.");
    }
    return !TryLookup(name, out Spec? spec) ? this["unknown"] : spec;
  }
  public bool TryLookup (string? name, [NotNullWhen(true)][MaybeNullWhen(false)] out Spec spec)
  {
    if (name is not null && ContainsKey(name))
    {
      spec = _specs[name];
      return true;
    }
    else
    {
      spec = null;
      return false;
    }
  }
  /// <summary>Initializes the library.</summary>
  /// <remarks>This must be called before the library is used.</remarks>
  public static Library InitializeLibrary ()
  {
    if (Loaded)
      return Instance;

    Stopwatch timer = Stopwatch.StartNew();

    Instance = [];

    foreach (string file in Directory.GetFiles(Environment.CurrentDirectory, "*.dll"))
    {
      try
      {
        _ = Assembly.LoadFile(file);
      }
      catch (FileLoadException)
      {
        Log(MsgClass.Warning, $"Failed to load assembly {file}.", nameof(Library));
      }
    }

    Collection<Assembly> assemblies = [.. AppDomain.CurrentDomain.GetAssemblies()];
    foreach (Assembly assembly in assemblies.OrderBy(static i => i.GetName().Name))
    {

      if (assembly.GetName().Name?.StartsWithAny(SCO, "System", "Microsoft", "Common") ?? false)
        continue;

      foreach (Type type in assembly.GetTypes().Where(t => (t.IsPublic || t.IsNestedPublic) && t.IsClass && t.GetCustomAttributes().IsNotEmpty))
      {
        if (type.GetCustomAttribute<OperationElementNameAttribute>(false) is { } attr)
        {
          Dictionary<string, PropertyInfo> attributes = [];
          Dictionary<string, object?> defaults = [];

          foreach (PropertyInfo pinfo in type.GetProperties().Where(pi => pi.GetCustomAttributes<OperationAttributeNameAttribute>(true).IsNotEmpty))
          {
            string? attrname = pinfo.GetCustomAttributes<OperationAttributeNameAttribute>(true).SingleOrDefault()?.AttributeName;
            object? defvalue = pinfo.GetCustomAttributes<OperationAttributeDefaultValueAttribute>(true).SingleOrDefault()?.DefaultValue;
            if (attrname is null)
              continue;
            attributes.Add(attrname, pinfo);
            defaults.Add(attrname, defvalue);
          }

          PropertyInfo? element_prop = type.
            GetProperties().
            SingleOrDefault(pi => pi.GetCustomAttributes<OperationListPropertiesAttribute>(true).IsNotEmpty);
          string? element_prop_type = element_prop is not null ? OperationMetadata.PropertyType : null;

          PropertyInfo? element_rule =
            type.
            GetProperties().
            SingleOrDefault(pi => pi.GetCustomAttributes<OperationRuleComponentAttribute>(true).IsNotEmpty);

          if (element_rule is not null && element_prop is not null)
          {
            Err.ThrowBadDef("You cannot place both OperationRuleComponent and OperationListProperties attributes on a single operation.");
          }

          element_prop ??= element_rule;
          element_prop_type = element_rule is null ? element_prop_type : OperationMetadata.RuleType;

          OperationMetadata om = new()
          {
            ElementName = attr.ElementName,
            OperationType = type,
            Attributes = attributes,
            ElementList = element_prop,
            ElementListType = element_prop_type,
            DefaultValues = defaults,
          };
          Instance._operations.Add(attr.ElementName, om);
          Instance._operations_by_type.Add(type, om);

          //An IOperation can't be a Spec, and should not contain them.
          continue;
        }

        if (type.IsAbstract && type.IsSealed && type.GetCustomAttribute<DefinitionExportAttribute>(false) is not null)
        {
          foreach (PropertyInfo prop in type.GetProperties(BindingFlags.Public | BindingFlags.Static))
          {
            if (prop.PropertyType == typeof(Spec) &&
                prop.GetCustomAttribute<DefinitionExportAttribute>() is not null)
            {
              Spec? spec = prop.GetValue(null) as Spec;
              spec.ThrowIfNull();
              Instance._specs[spec.Name.ToLower(CIIC)] = spec;
            }
          }
        }
      }
    }

    foreach (string path in Directory.EnumerateFiles("Specs"))
    {
      string fpath = Path.GetFullPath(path);
      foreach (Spec spec in SpecInstructionParser.LoadSpecFile(fpath))
      {
        Instance._specs[spec.Name.ToLower(CIIC)] = spec;
      }
    }

    Log(MsgClass.BlueInfo, $"{Instance._specs.Count} Specs Loaded.", nameof(Library));
    Loaded = true;

    timer.Stop();

    Instance.InitTime = timer.Elapsed;

    return Instance;
  }
  /// <summary>Provides the <see cref="Spec"/> for the provided file path.</summary>
  public string? CheckFile (string path)
  {
    foreach (KeyValuePair<string, ReadOnlyCollection<InferenceNode>> fi in SpecInferences)
    {
      foreach (InferenceNode node in fi.Value)
      {
        if (node.CheckFile(path))
        {
          Log(MsgClass.BlueInfo, $"File match found. Using {fi.Key} as Spec.", this);
          return fi.Key;
        }
      }
    }
    return null;
  }

  public void Add (string key, Spec value) => _specs.Add(key.ToLower(CIIC), value);
  public void AddRange (IEnumerable<KeyValuePair<string, Spec>> list) => _specs.AddRange(list);
  public bool ContainsKey (string key) => _specs.ContainsKey(key.ToLower(CIIC));
  public bool TryGetValue (string key, [MaybeNullWhen(false)] out Spec value) => _specs.TryGetValue(key.ToLower(CIIC), out value);
  public void Add (KeyValuePair<string, Spec> item) => _specs.Add(item.Key.ToLower(CIIC), item.Value);
  IEnumerator IEnumerable.GetEnumerator () => _specs.GetEnumerator();
  bool IPrintable.HasHeaderLine => true;
  public override string ToString () =>
    $"Library {{ Specs: {_specs.Count}, Operations: {_operations.Count} }}";
  public void Print (int indent)
  {
    LogPart(MsgClass.GreenInfo, "Library");
    LogPart(MsgClass.BlueInfo, " { ");
    LogPart(MsgClass.BlueValue, $"Specs: {_specs.Count}");
    LogPart(MsgClass.BlueInfo, ", ");
    LogPart(MsgClass.BlueValue, $"Operations: {_operations.Count}");
    LogPart(MsgClass.BlueInfo, " } ");
    NewLine();
    foreach (KeyValuePair<string, Spec> kvp in _specs)
    {
      LogPart(MsgClass.GreenInfo, "  Spec");
      LogPart(MsgClass.BlueInfo, " { ");
      LogPart(MsgClass.BlueValue, $"Name: {kvp.Value.Name}");
      LogPart(MsgClass.BlueInfo, " } ");
      NewLine();
      NewLine();
      LogPart(MsgClass.BlueValue, kvp.Value.Serialize());
      NewLine();
    }

    foreach (KeyValuePair<string, OperationMetadata> iop in _operations)
    {
      LogPart(MsgClass.GreenInfo, "  Operation");
      LogPart(MsgClass.BlueInfo, " { ");
      LogPart(MsgClass.BlueValue, $"Type: {iop.Value.OperationType}");
      LogPart(MsgClass.BlueInfo, ", ");
      LogPart(MsgClass.BlueValue, $"Attribute Count: {iop.Value.Attributes.Count}");
      LogPart(MsgClass.BlueInfo, ", ");
      LogPart(MsgClass.BlueValue, $"PropList: {iop.Value.ElementList?.Name ?? "None"}");
      LogPart(MsgClass.BlueInfo, ", ");
      LogPart(MsgClass.BlueValue, $"ElementName: {iop.Key}");
      LogPart(MsgClass.BlueInfo, " } ");
      NewLine();
    }
  }

  public IEnumerator<Spec> GetEnumerator () => _specs.Values.GetEnumerator();
  IEnumerator<KeyValuePair<string, Spec>> IEnumerable<KeyValuePair<string, Spec>>.GetEnumerator () => _specs.GetEnumerator();

  IEnumerable<string> IReadOnlyDictionary<string, Spec>.Keys => _specs.Keys;
  public IEnumerable<Spec> Values => _specs.Values;
  public int Count => _specs.Count;
  [DisallowNull]
  [NotNull]
  public static Library? Instance { get => field ?? InitializeLibrary(); private set; }
}
