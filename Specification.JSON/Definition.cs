#pragma warning disable RE0001 // Invalid regex pattern

using Parser.Specification;

using RT = Parser.Tokens.TokenRuleType;

namespace Specification.JSON;

/// <summary>Defines a JSON Specification.</summary>
[DefinitionExport]
public static class Definition
{
  [DefinitionExport]
  public static Spec Spec => new()
  {
    Name = "json",
    FileInferences = [IfN(ExtIs, "json")],
    Operations = [
      //Operation.CreateCursor("json_cursor", 0),
      //ByteReadOperation.ReadRemainingBin("json_utf8", "json_cursor"),
      //TODO: Feed to JSON Reader
      //Operation.CopyKey("json_object", "result"),
      //TODO: Enhance Spec to analyse content.
      //TODO: Validate?
      new TokenizeOperation { InputKey = "text", OutputKey = "tokens", Tokenizer = "xparser" },
      new TokenizeOperation { InputKey = "text", OutputKey = "tokens_capture", Tokenizer = "capture" },
      new DebugToStringOperation { InputKey = "tokens" },
      new DebugToStringOperation { InputKey = "tokens_capture" },
      new DebugPrintKeyOperation { InputKey = "tokens" },
      new DebugPrintKeyOperation { InputKey = "tokens_capture" },
      new TokenAssembleOperation { InputKey = "tokens", OutputKey = "tokens_assembled" },
      new DebugToStringOperation { InputKey = "tokens_assembled", ContinueOnFail = true },
      new JSONOperation { InputKey = "tokens_assembled" , OutputKey = "json", ContinueOnFail = true },
      new DebugToStringOperation { InputKey = "json", ContinueOnFail = true },
      new NodeOperation { InputKey = "tokens_capture", OutputKey = "nodes", ContinueOnFail = true },
      new DebugToStringOperation { InputKey = "nodes", ContinueOnFail = true },
      ],
    RxOpt = ROML | ROIPW | ROEC | ROSL,
    IsTextFile = true,
    SC = SCO,
    GroupTokenRules = [
      new(RT.Recursive, "Property", "n:Str x:Co v:{Null|Bool|Array|Undef|Num|Str|Object}"),
      new(RT.Recursive, "Array", "x:Ao va:{Null|Bool|Array|Undef|Num|Str|Object} x:Ac"),
      new(RT.Recursive, "Object", "x:Bo va:Property x:Bc"),
    ],
    TokenRules = [
      new(RT.Competitive, "Str", @"""([^\\""]|\\.)*"""),
      new(RT.TokenMatch, "Num", @"-?(\d+(\.\d*)?|\.\d+)"),
      new(RT.TokenMatch, "Bool", @"\b(true|false)\b"),
      new(RT.TokenMatch, "Null", @"\bnull\b"),
      new(RT.TokenMatch, "Undef", @"\bundefined\b"),
      .. TokenRule.MakeSingleCharRules("{}[]:,", RT.TokenExact, "Bo", "Bc", "Ao", "Ac", "Co", "Cm"),
      new(RT.ErrorMatch, "None", @"}(?=[^}]*\z)\s*(?<error_pos>\S[\s\S]*?)\s*\z"),
      new(RT.ErrorMatch, "None", @"[]}](?=[^}\][{]*[\]\}])\s*(?<error_pos>\,)\s*[\}\]]"),
      ]
  };
}
