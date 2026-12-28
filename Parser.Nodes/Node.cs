#pragma warning disable CA1710 // Identifiers should have correct suffix
#pragma warning disable format // Formatting

namespace Parser.Nodes;
public abstract class Node : INode
{
  public Collection<INode> Children { get; init; } = [];
  public Dictionary<string, INode> Properties { get; init; } = [];
  public Dictionary<string, object> Data { get; init; } = [];

  bool IPrintable.HasHeaderLine => true;

  public override string ToString () => $"{this.TypeName} (C:{Children.Count}, P:{Properties.Count}, D:{Data.Count})";
  public abstract string Serialize ();
  [SS("regex")]
  protected const string DataValue = @"\$\{(?'key'\w+)\}";
  [SS("regex")]
  protected const string NodeValue = @"&\{(?'key'\w+)\}";
  [SS("regex")]
  protected const string ChildrenValue = @"%\{(?'delim'[^}]*)\}";
  protected string ParseSerializer (string format)
  {
    string result = format;

    MatchCollection data_reps = Regex.Matches(result, DataValue);
    MatchCollection prop_reps = Regex.Matches(result, NodeValue);
    MatchCollection chld_reps = Regex.Matches(result, ChildrenValue);

    foreach (Match entry in data_reps.Cast<Match>())
    {
      string key = entry.Groups["key"].Value;
      string val = $"{Data[key]}";
      result = result.Replace(entry.Index, entry.Length, val);
    }

    foreach (Match entry in prop_reps.Cast<Match>())
    {
      string key = entry.Groups["key"].Value;
      string val = $"{Properties[key].Serialize()}";
      result = result.Replace(entry.Index, entry.Length, val);
    }

    foreach (Match entry in chld_reps.Cast<Match>())
    {
      string delim = entry.Groups["delim"].Value;
      string val = $"{Children.Serialize(delim)}";
      result = result.Replace(entry.Index, entry.Length, val);
    }

    return result;
  }
  public bool Equals (INode? other) => ((INode) this).Equals(other);
  protected static void PrintItem (int indent, object item)
  {
    switch (item)
    {
      case string s:
        LogPart(MsgClass.Forced, s);
        break;
      case QString q:
        LogPart(MsgClass.Forced, q);
        break;
      case IPrintable ip:
        ip.Print(indent);
        break;
      default:
        LogPart(MsgClass.Forced, item.ToString() ?? "<null>");
        break;
    }
  }
  protected static void PrintCollection<T> (int indent, string name, IEnumerable<T> list, Func<T, object>? selector = null, Func<T, string>? key_selector = null)
  {
    string sp = new(' ', indent);
    string sp2 = new(' ', indent + 2);

    Collection<T> clist = [.. list];
    if (clist.Count == 0)
    {
      LogPart(MsgClass.BlueInfo, sp + "No " + name);
      NewLine();
    }
    else
    {
      LogPart(MsgClass.BlueInfo, sp + name + ":");
      NewLine();

      for (int i = 0; i < clist.Count; i++)
      {
        T item = clist[i];

        object value = item is null ? "<null>" : item;
        string key = $"{i}";

        if (selector is not null && item is not null)
        {
          value = selector(item);
        }

        if (key_selector is not null)
        {
          key = key_selector(item);
        }

        LogPart(MsgClass.GreenInfo, sp2 + key);
        LogPart(MsgClass.Warning, ": ");
        PrintItem(indent + 4, value);
        NewLine();
      }
    }
  }
  public void Print (int indent)
  {
    string sp = new(' ', indent);
    string sp2 = new(' ', indent + 2);

    LogPart(MsgClass.Forced, this.TypeName);
    LogPart(MsgClass.BlueInfo, $" (D:{Data.Count}, C:{Children.Count}, P:{Properties.Count})");
    NewLine();

    PrintCollection(indent, "Data", Data.ToList(), kvp => kvp.Value, kvp => kvp.Key);
    PrintCollection(indent, "Properties", Properties.ToList(), kvp => kvp.Value, kvp => kvp.Key);
    PrintCollection(indent, "Children", Children);
  }
}
