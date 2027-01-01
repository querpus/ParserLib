using System.Xml.Linq;

using Parser.Condition;
using Parser.Ops.Text;

namespace Parser.Ops;

public static class OperationSerializer
{
  private static Library? _libRef;
  public static string? Serialize (IOperation? operation)
  {
    _libRef ??= Library.InitializeLibrary();

    Type? opType = operation?.GetType();

    if (opType is null)
      return null;

    OperationMetadata? om = _libRef.LookupOperation(opType);

    if (om is null)
      return null;

    string result = "<" + om.ElementName;

    foreach (var kvp in om.Attributes)
    {
      PropertyInfo prop = kvp.Value.PropertyInfo;
      object? cur_value = prop.GetValue(operation);
      string attr_name = kvp.Key;
      string? attr_value = cur_value switch
      {
        null => null,
        _ when cur_value.Equals(om.Attributes[attr_name].DefaultValue) => null,
        string s => s,
        int i => i.ToString(CIIC),
        decimal d => d.ToString(CIIC),
        bool b => b.ToString(),
        //ISerializable serializable => serializable.Serialize(),
        IEnumerable<string> string_list => string_list.TextJoin(" "),
        //IEnumerable<ISerializable> serial_list => serial_list.TextJoin(" "),
        _ => cur_value.ToString()
      };

      if (attr_value is null)
      {
        continue;
      }

      result += " " + attr_name + "='" + attr_value + "'";
    }

    Collection<string> internal_content = [];

    if (om.ElementList is PropertyInfo prop_prop)
    {
      object? values = prop_prop.GetValue(operation);

      if (values is IEnumerable<ContentProperty> cps)
      {
        foreach (ContentProperty cp in cps)
        {
          internal_content.Add(cp.Serialize());
        }
      }
      if (values is IEnumerable<TokenRule> trs)
      {
        foreach (TokenRule tr in trs)
        {
          internal_content.Add(tr.Serialize());
        }
      }
    }

    if (internal_content.IsEmpty)
    {
      result += "/>";
    }
    else
    {
      result += ">\n  ";
      result += internal_content.TextJoin("\n  ");
      result += "\n";
      result += "</" + om.ElementName + ">";
    }

    return result;
  }

  public static string SerializeStrategy (OperationStrategy? strat)
  {
    string result = "<Strategy name=\"default\">\n";

    foreach (IOperation op in strat ?? [])
    {
      result += $"  {op.Serialize()}\n";
    }

    result += "</Strategy>";

    return result;
  }
}

public static class OperationFactory
{
  private static readonly XNamespace NS = "Parser/Spec";

  private static string? GetA (string name, XElement? parent = null) => parent?.Attribute(name)?.Value;
  private static int GetI (string name, XElement? parent = null) => GetA(name, parent)?.ToInt(-1) ?? -1;
  private static string? GetS (string name, XElement? parent = null) => GetA(name, parent);
  //private static bool GetB (string name, XElement? parent = null, bool valueIfNull = false) => GetA(name, parent)?.ToBool(valueIfNull) ?? valueIfNull;
  private static Collection<IOperation> GetOps (XElement? parent = null)
  {
    IfDepth++;
    IfDictionary[IfDepth] = null;
    IEnumerable<IOperation?> ops = [.. parent?.Elements().Select(Produce) ?? []];
    IfDepth--;
    IEnumerable<IOperation> opsnn = ops.Where(i => i is not null)!;
    return [.. opsnn];
  }
  private static SwitchCaseItem GetCase (XElement? parent = null) => new()
  {
    Value = parent?.Attribute("value")?.Value,
    Operations = GetOps(parent)
  };
  private static SwitchCaseItem? GetDefault (XElement? parent = null)
  {
    IEnumerable<SwitchCaseItem> cases = GetElems("Default", parent).Select(GetCase);

    return cases.IsEmpty ? null : cases.Single();
  }
  private static IEnumerable<SwitchCaseItem> GetSwitchCases (XElement? parent = null)
  {
    IEnumerable<SwitchCaseItem> cases = GetElems("Case", parent).Select(GetCase);
    XElement? def = GetElems("Default", parent).FirstOrDefault();

    return cases;
  }
  private static IfBlockConditional GetIfOption (XElement? parent = null) => new()
  {
    Condition = parent?.Attribute(NS + "condition")?.Value,
    Operations = GetOps(parent)
  };
  private static Collection<ContentProperty> GetPropertyList (XElement? parent = null)
  {
    Collection<ContentProperty> result = [];
    foreach (XElement prop in parent?.Elements(NS + "Property") ?? [])
    {
      string? name = GetS("name", prop);
      string? cvar = GetA("content_var", prop);
      string? cont = GetA("content", prop);

      ContentProperty prop_def = new() { Content = cont, ContentKey = cvar, PropertyName = name ?? SE };
      result.Add(prop_def);
    }
    return result;
  }
  private static IEnumerable<XElement> GetElems (string name, XElement? parent = null) => parent?.Elements(NS + name) ?? [];
  private static readonly Dictionary<int, IfOperation?> IfDictionary = new() { [0] = null };
  private static int IfDepth;
  public static IOperation? Produce (XElement? element)
  {
    try
    {
      if (element is null)
        throw new UnknownOperationException("Element was null.");

      int target = GetI("target", element);
      int position = GetI("position", element);
      int length = GetI("length", element);
      //int divisor = GetI("divisor", element);
      //int dividend = GetI("dividend", element);

      string? initial_var = GetS("initial_var", element);
      string? target_var = GetS("target_var", element);
      string? output_var = GetS("output_var", element);
      string? input_var = GetS("input_var", element);
      string? content_var = GetS("content_var", element);
      string? cursor_var = GetS("cursor_var", element);
      string? position_var = GetS("position_var", element);
      string? length_var = GetS("length_var", element);
      string? list_var = GetS("list_var", element);
      string? user_var = GetS("user_var", element);
      string? check_var = GetS("check_var", element);
      //string dividend_var = GetS("dividend_var", element);
      //string divisor_var = GetS("divisor_var", element);
      //string extracted_var = GetS("extracted_var", element);

      string? condition = GetS("condition", element);
      string? message = GetS("message", element);
      string? value = GetS("value", element);
      string? name = GetS("name", element);
      string? type = GetS("type", element);
      string? key_type = GetS("key_type", element);
      string? value_type = GetS("value_type", element);
      string? endian = GetS("endian", element);
      string? encoding = GetS("encoding", element);
      string? pattern = GetS("pattern", element);
      //string tokenizer = GetS("tokenizer", element);

      //bool strict = GetB("strict", element);
      //bool binary = GetB("binary", element);

      string lname = element.Name.LocalName;

      if (lname is "If")
      {
        IfBlockConditional section = GetIfOption(element);
        IfOperation block = new() { Options = [section] };
        IfDictionary[IfDepth] = block;
        return block;
      }

      if (lname is "ElseIf")
      {
        IfOperation? @if = IfDictionary[IfDepth] ?? throw Err.ThrowBadDef("ElseIf block without preceding If block.");
        IfBlockConditional section = GetIfOption(element);
        @if.Options.Add(section);
        return null;
      }

      if (lname is "Else")
      {
        IfOperation? @if = IfDictionary[IfDepth] ?? throw Err.ThrowBadDef("ElseIf block without preceding If block.");
        IfBlockConditional section = GetIfOption(element);
        @if.Options.Add(section);
        _ = IfDictionary.Remove(IfDepth);
        return null;
      }

      //Reset block if any non-conditional block is reached.
      //This allows for multiple if blocks in a row without else if/else sections.
      IfDictionary[IfDepth] = null;

      OperationMetadata? optype = Library.Instance.LookupOperation(lname);

      if (optype is not null)
      {
        if (Activator.CreateInstance(optype.OperationType) is not IOperation op)
          throw Err.ThrowBadDef($"Operation {lname} could not be created.");

        foreach (XAttribute attr in element.Attributes())
        {
          if (optype.Attributes.TryGetValue(attr.Name.LocalName, out var prop_meta))
          {
            var attr_value = attr.Value;
            var prop = prop_meta.PropertyInfo;

            if (prop.PropertyType == typeof(int))
            {
              int? converted_value = attr_value.ToInt() ?? throw Err.ThrowBadDef($"Invalid value for property<int> {prop.Name}: {attr_value}");
              prop.SetValue(op, converted_value);
            }
            else if (prop.PropertyType == typeof(bool))
            {
              bool? converted_value = attr_value.ToBool() ?? throw Err.ThrowBadDef($"Invalid value for property<bool> {prop.Name}: {attr_value}");
              prop.SetValue(op, converted_value);
            }
            else if (prop.PropertyType == typeof(decimal))
            {
              decimal? converted_value = attr_value.ToDecimal() ?? throw Err.ThrowBadDef($"Invalid value for property<decimal> {prop.Name}: {attr_value}");
              prop.SetValue(op, converted_value);
            }
            else
            {
              prop.SetValue(op, attr_value);
            }
          }
        }
        var loaded_props = GetPropertyList(element);

        if (loaded_props.Count > 0 && optype.ElementList is not null)
        {
          var list = optype.ElementList.GetValue(op);

          if (list is IList<ContentProperty> props)
          {
            props.AddRange(loaded_props);
          }
          else if (optype.ElementList.CanWrite && optype.ElementList.PropertyType.IsAssignableFrom(typeof(Collection<ContentProperty>)))
          {
            optype.ElementList.SetValue(op, loaded_props);
          }
        }

        //else if (optype.PropertyList is not null && GetElems("Property", element).IsNotEmpty)
        //{
        //  var list = optype.PropertyList.GetValue(op);

        //  if (list is IList<ContentProperty> props)
        //  {
        //    props.AddRange(GetPropertyList());
        //  }
        //  else if (optype.PropertyList.CanWrite && optype.PropertyList.PropertyType.IsAssignableFrom(typeof(Collection<ContentProperty>)))
        //  {
        //    optype.PropertyList.SetValue(op, new Collection<ContentProperty>(GetPropertyList(element)));
        //  }
        //}
        //OperationPropertyAttribute? attr_name_attr = prop.GetCustomAttribute<OperationPropertyAttribute>(true);
        //OperationListPropertiesAttribute? attr_list_comp = prop.GetCustomAttribute<OperationListPropertiesAttribute>(true);
        //  string parent = prop.DeclaringType?.Name ?? "<null>";

        //  if (prop.CanWrite && attr_name_attr is not null)
        //  {
        //    string attr_name = attr_name_attr.AttributeName;
        //    string? attr_value = GetA(attr_name, element);

        //    if (attr_value is not null)
        //    {
        //      if (prop.PropertyType == typeof(int))
        //      {
        //        int? converted_value = attr_value.ToInt() ?? throw Err.ThrowBadDef($"Invalid value for property<{prop.PropertyType.Name}> {prop.Name}: {attr_value}");
        //        prop.SetValue(op, converted_value);
        //      }
        //      else if (prop.PropertyType == typeof(bool))
        //      {
        //        bool? converted_value = attr_value.ToBool() ?? throw Err.ThrowBadDef($"Invalid value for property<bool> {prop.Name}: {attr_value}");
        //        prop.SetValue(op, converted_value);
        //      }
        //      else
        //      {
        //        prop.SetValue(op, attr_value);
        //      }
        //    }
        //  }
        //  else if (attr_name_attr is not null && !prop.CanWrite)
        //  {
        //    Log(MsgClass.Warning, $"Property in {parent}: '{prop.Name}' is not able to be written to, but is marked to be assigned.", "OperationFactory");
        //  }
        //  else if (attr_list_comp is not null)
        //  {
        //    var list = prop.GetValue(op);

        //    if (list is IList<ContentProperty> props)
        //    {
        //      props.AddRange(GetPropertyList(element));
        //    }
        //  }
        //}

        if (op is
          ForCountOperation or
          ForEachOperation or
          ReadDataOperation or
          IfOperation or
          SwitchOperation or
          ExternalOperation<dynamic, object> or
          WhileOperation
        )
        {
          goto OldMethod;
        }

        return op;
      }
      else
      {
        Log(MsgClass.Warning, $"Operation {lname} is not marked with attributes.", nameof(OperationFactory));
      }

    OldMethod:

      return lname switch
      {
        //"Jump" when target > 0 => new JumpOperation
        //{
        //  TargetIndex = target
        //},
        //"Jump" when target_var.IsNotEmpty => new JumpOperation
        //{
        //  TargetIndexVar = target_var
        //},
        //"Jump" => new JumpOperation
        //{
        //  TargetLabel = name
        //},
        //"Label" => new OperationLabel
        //{
        //  Name = name
        //},
        "ReadData" when length_var.IsEmpty => new ReadDataOperation
        {
          Mode = type,
          Length = length == -1 ? type switch { "byte" => 1, "short" => 2, "int" => 4, "long" => 8, _ => -1 } : length,
          ContentKey = content_var,
          CursorKey = cursor_var,
          Position = position,
          PositionKey = position_var,
          OutputKey = output_var,
          Endianness = endian,
          Encoding = encoding,
        },
        "ReadData" when length_var.IsNotEmpty => new ReadDataOperation
        {
          Mode = type,
          LengthKey = length_var,
          OutputKey = output_var,
          ContentKey = content_var,
          CursorKey = cursor_var,
          Position = position,
          PositionKey = position_var,
          Endianness = endian,
          Encoding = encoding,
        },
        //"MakeCursor" => new MakeCursorOperation
        //{
        //  CursorKey = cursor_var,
        //  ContentKey = content_var,
        //  Position = position == DNE ? 0 : position
        //},
        //"SetCursorPos" => new SetCursorOperation
        //{
        //  CursorKey = cursor_var,
        //  Position = position,
        //  PositionKey = position_var
        //},
        //"Tokenize" => new TokenizeOperation
        //{
        //  InputKey = input_var,
        //  OutputKey = output_var,
        //  Tokenizer = tokenizer
        //},
        //"TokenAssemble" => new TokenAssembleOperation
        //{
        //  InputKey = input_var,
        //  OutputKey = output_var
        //},
        //"Terminate" => new EndOperation
        //{
        //  Success = GetB("success", element, true)
        //},
        // These are setup during unpacking, so they can be used as placeholders for
        // break/continue targets in loops and switches. They will be replaced with the
        // correct target index during unpacking.
        //"Break" => new BreakOperation(),
        //"Continue" => new ContinueOperation(),
        "Switch" => new SwitchOperation
        {
          ConditionString = condition,
          Cases = [.. GetSwitchCases(element)],
          Default = GetDefault(element)
        },
        "ForCount" => new ForCountOperation
        {
          CursorKey = cursor_var,
          Length = length,
          LengthKey = length_var,
          Operations = GetOps(element),
        },
        "While" => new WhileOperation
        {
          Condition = condition,
          CursorKey = cursor_var,
          Operations = GetOps(element),
        },
        "Prompt" => new PromptOperation
        {
          Message = message ?? SE,
          UserKey = user_var,
          Validation = null, //TODO: Add validation support! regex?
        },
        "ForEach" => new ForEachOperation
        {
          CursorKey = cursor_var,
          ListKey = list_var,
          Operations = GetOps(element),
        },
        //"Initialize" => new InitializeOperation
        //{
        //  InitialKey = initial_var,
        //  Type = type,
        //  KeyType = key_type,
        //  ValueType = value_type,
        //},
        //"AddItem" => new AddItemOperation
        //{
        //  ListKey = list_var,
        //  Type = type,
        //  Parameters = GetPropertyList(element)
        //},
        //"Print" => new DebugPrintKeyOperation { InputKey = check_var },
        // TODO: Replace with expression evaluation system that can handle
        // more than just basic math operations. It is built.
        //"Divide" => new DivideOperation
        //{
        //  DividendKey = dividend_var,
        //  DivisorKey = divisor_var,
        //  Dividend = dividend == -1 ? 0 : dividend,
        //  Divisor = divisor == -1 ? 0 : divisor,
        //  OutputKey = output_var,
        //},
        //"Split" => new SplitOperation
        //{
        //  InputKey = input_var,
        //  OutputKey = output_var,
        //  Procedure = type,
        //  Delims = []
        //  //TODO: Finish this...
        //},
        //"Extract" => new ExtractOperation
        //{
        //  InputKey = input_var,
        //  OutputKey = output_var,
        //  ExtractedKey = extracted_var,
        //  Pattern = pattern,
        //},
        //"Load" => new LoadOperation
        //{
        //  InputKey = input_var,
        //  OutputKey = output_var,
        //  IgnoreMissing = !strict,
        //  LoadBinary = binary,
        //},
        _ => Err.ThrowBadDef($"Unknown Command {element.Name.LocalName}.")
      };
    }
    catch (OperationException oe)
    {
      Log(MsgClass.Error, oe.Message, "OperationFactory");
      throw;
    }
  }
}
