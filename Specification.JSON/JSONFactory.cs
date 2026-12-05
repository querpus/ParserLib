#pragma warning disable CA1710 // Identifiers should have correct suffix

using System.Linq;

using Parser.Nodes;

namespace Specification.JSON;

public static class JSONFactory
{
  private static IJSONNode TreeLoop (object? input) => input switch
  {
    null => new JSONNullValue(),
    decimal d => new JSONNumberValue(d),
    string s => new JSONStringValue(s),
    bool b => new JSONBoolValue(b),
    IEnumerable<IProperty<object>> props => new JSONObject() { Properties = (from item in props select new KeyValuePair<string, IJSONNode>(item.Key, TreeLoop(item?.Value) ?? new JSONNullValue())).ToDictionary() },
    IEnumerable<object> list => new JSONArray() { Values = [.. (from item in list select TreeLoop(item))] },
    _ => new JSONObject() { Properties = (from prop in input?.GetType().GetProperties(System.Reflection.BindingFlags.Instance) select new KeyValuePair<string, IJSONNode>(prop.Name, TreeLoop(prop?.GetValue(input)) ?? new JSONNullValue())).ToDictionary() },
  };

  public static IJSONNode Generate (object input) => TreeLoop(input);
  public static IJSONNode Generate (INode node)
  {
    if (node is JSONContentNode valueNode)
    {
      string v = valueNode.Content;
      return v switch
      {
        "null" => new JSONNullValue(),
        string when decimal.TryParse(v, out decimal d) => new JSONNumberValue(d),
        "true" => new JSONBoolValue(true),
        "false" => new JSONBoolValue(false),
        string s => new JSONStringValue(s)
      };
    }
    else if (node is JSONObjectNode objectNode)
    {
      var jsonObject = new JSONObject();
      foreach (var (key, value) in objectNode.Properties)
      {
        jsonObject.Add(key, Generate(value));
      }
      return jsonObject;
    }
    else if (node is JSONArrayNode arrayNode)
    {
      var jsonArray = new JSONArray();
      foreach (var item in arrayNode.Children)
      {
        jsonArray.Add(Generate(item));
      }
      return jsonArray;
    }
    else
    {
      throw new NotSupportedException($"Unsupported node type: {node.GetType().Name}");
    }
  }
}
