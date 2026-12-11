#pragma warning disable CA1710 // Rename Parser.Library to end in either 'Dictionary' or 'Collection'

using Parser.Inference;

namespace Parser;

public sealed class Library : IReadOnlyDictionary<string, Spec>, IPrintable, IReadOnlyCollection<Spec>
{
  private readonly Dictionary<string, Spec> _specs = [];
  private readonly Dictionary<string, Type> _operations = [];
  /// <summary>The singleton instance of this object.</summary>
  private Dictionary<string, ReadOnlyCollection<InferenceNode>> SpecInferences =>
    [.. _specs.Select(
      item => new KeyValuePair<string, ReadOnlyCollection<InferenceNode>>(item.Key, item.Value.FileInferences)) ?? throw new InvalidOperationException("Library must be initialized.")];

  private Library ()
  {
    _specs.Add(DefaultSpec.SpecLoader.Name, DefaultSpec.SpecLoader);
    _specs.Add(DefaultSpec.TextByLines.Name, DefaultSpec.TextByLines);
    _specs.Add(DefaultSpec.Unknown.Name, DefaultSpec.Unknown);
  }
  public Spec this[string key] { get => _specs[key.ToLower(CIIC)]; set => _specs[key.ToLower(CIIC)] = value; }
  public Spec? Lookup (string? name) => name is not null && ContainsKey(name) ? _specs[name] : null;
  public Type? LookupOperation (string? name) => name is not null && _operations.TryGetValue(name, out Type? optype) ? optype : null;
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
  /// <param name="domain">The domain that we are loading the <see cref="Spec"/> objects from.</param>
  public static Library InitializeLibrary (AppDomain domain)
  {
    Instance = new();
    domain.ThrowIfNull();

    foreach (string file in Directory.GetFiles(domain.BaseDirectory, "*.dll"))
    {
      _ = Assembly.LoadFrom(file);
    }

    List<Assembly> assemblies = [.. domain.GetAssemblies()];
    Dictionary<string, Type> operation_lookup = [];
    foreach (Assembly assembly in assemblies.OrderBy(static i => i.GetName().Name))
    {
      if (assembly.GetName().Name?.StartsWithAny(SCO, "System", "Microsoft", "Common") ?? false)
        continue;

      foreach (Type type in assembly.GetTypes().Where(t => t.IsClass))
      {
        if (!type.CustomAttributes.Any(a => a.AttributeType.Name.Like("OperationAttributeNameAttribute", "OperationElementNameAttribute", "OperationListComponentAttribute", "DefinitionExportAttribute")))
        {
          continue;
        }

        foreach (PropertyInfo prop in type.GetProperties())
        {
          bool isSpec = prop.PropertyType.Name.Is(nameof(Spec));
          bool isOp = prop.PropertyType.IsAssignableTo(typeof(IOperation));
          bool isMarked = prop.GetCustomAttribute<DefinitionExportAttribute>() is not null;
          OperationElementNameAttribute? attr = prop.GetCustomAttribute<OperationElementNameAttribute>();
          if (isSpec && isMarked)
          {
            Spec? check = prop.GetValue(null) as Spec;
            check.ThrowIfNull();
            Instance._specs[check.Name.ToLower(CIIC)] = check;
          }
          if (isOp && attr is not null)
          {
            string elem_name = attr.ElementName;
            Instance._operations.Add(elem_name, type);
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
  public void Print (int indent)
  {

  }

  public IEnumerator<Spec> GetEnumerator () => _specs.Values.GetEnumerator();
  IEnumerator<KeyValuePair<string, Spec>> IEnumerable<KeyValuePair<string, Spec>>.GetEnumerator () => _specs.GetEnumerator();

  IEnumerable<string> IReadOnlyDictionary<string, Spec>.Keys => _specs.Keys;
  public IEnumerable<Spec> Values => _specs.Values;
  public int Count => _specs.Count;
  [NotNull]
  public static Library? Instance { get; private set; }

  bool IPrintable.HasHeaderLine => true;
}
