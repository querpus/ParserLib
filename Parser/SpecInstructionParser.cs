#pragma warning disable CA1710 // Rename Parser.Library to end in either 'Dictionary' or 'Collection'

using System.Xml.Linq;

using Parser.Inference;
using Parser.Specification;

namespace Parser;

public static class SpecInstructionParser
{
  private static readonly XNamespace Ns = "Parser/Spec";
  public static IEnumerable<Spec> LoadSpecFile (string path)
  {
    string ext = Path.GetExtension(path)[1..];
    if (ext.Like("xml"))
    {
      return LoadSpecXML(path);
    }

    if (ext.Like("spec"))
    {
      Log(MsgClass.Warning, $".spec files are not supported yet. '{path}'", "SpecInstructionParser");
      return [];
    }

    if (ext.Like("json"))
    {
      Log(MsgClass.Warning, $".json files are not supported yet. '{path}'", "SpecInstructionParser");
      return [];
    }

    Log(MsgClass.Warning, $"Loading spec file '{path}' failed.", "SpecInstructionParser");
    return [];
  }
  /// <summary>Loads a spec as an XML document.</summary>
  /// <param name="path">The path to the file.</param>
  /// <returns>A list of <see cref="Spec"/> objects that were parsed.</returns>
  /// <exception cref="InvalidDataException"></exception>
  public static IEnumerable<Spec> LoadSpecXML (string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);

    XDocument doc = XDocument.Load(path);

    IEnumerable<XElement> specElements =
        doc.Root?
            .Elements(Ns + "Spec")
        ?? throw new InvalidDataException(
            "Definition does not contain a Spec element.");

    foreach (XElement specElement in specElements)
    {
      var name = GetRequiredAttribute(specElement, "name");
      var type = GetRequiredAttribute(specElement, "type");

      yield return new Spec
      {
        Name = name,
        IsTextFile = type.Like("text", "string"),
        RxOpt = ParseRegex(specElement.Element(Ns + "RegexOptions")?.Value ?? ""),
        DefaultRuleSet = ParseRuleTypes(specElement.Element(Ns + "DefaultRuleSet")?.Value ?? ""),
        TokenRules = ParseRules(specElement.Element(Ns + "TokenRules")),
        GroupTokenRules = ParseRules(specElement.Element(Ns + "GroupTokenRules")),
        //TokenCompatLookup = ParseTokenLookups(specElement.Element(Ns + "TokenLookups")),
        FileInferences = [InferenceNodeFactory.Produce(specElement.Element(Ns + "FileInferences"))],
        Operations = [.. specElement.
          Elements(Ns + "Strategy")?.
          Where(s => s.Attribute("name")?.Value.Like("default") ?? true).
          Elements()?.
          Select(OperationFactory.Produce).
          Where(c => c is not null).
          Cast<IOperation>() ?? []]
      };
    }
  }

  private static string GetRequiredAttribute (XElement parent, string name)
  {
    var attr = (parent.Attribute(name)?.Value) ?? throw new InvalidDefinitionException($"No attribute '{name}' on spec.");
    if (attr.IsEmpty)
      throw new InvalidDefinitionException($"Attribute '{name}' was an empty string.");
    return attr;
  }

  private static Collection<TokenRule> ParseRules (XElement? rulesElement)
  {
    Collection<TokenRule> result = [];

    if (rulesElement == null)
      return result;

    foreach (XElement rule in rulesElement.Elements(Ns + "Rule"))
    {
      string type = rule.Element(Ns + "Type")?.Value ?? "None";
      string assign = rule.Element(Ns + "TypeToAssign")?.Value ?? "None";
      string data = rule.Element(Ns + "Data")?.Value.Trim() ?? "";

      try
      {
        result.Add(new TokenRule(ParseRuleTypes(type), assign, data));
      }
      catch (OperationBadDefinitionException ex)
      {
        Log(MsgClass.Warning, $"Failed to parse rule {assign}: {ex.Message}", "SpecInstructionParser");
      }
    }

    return result;
  }

  private static RegexOptions ParseRegexOption (string opt) => opt switch
  {
    "IgnoreCase" => RegexOptions.IgnoreCase,
    "Multiline" => RegexOptions.Multiline,
    "Singleline" => RegexOptions.Singleline,
    "IgnorePatternWhitespace" => RegexOptions.IgnorePatternWhitespace,
    "ExplicitCapture" => RegexOptions.ExplicitCapture,
    _ => throw Err.ThrowBadDef($"Invalid regex option {opt}")
  };

  private static RegexOptions ParseRegex (string value) => value.
    Split(' ', SSORT).
    Aggregate(
      RegexOptions.None,
      (current, token) => current | ParseRegexOption(token));

  private static RT ParseRuleTypes (string value) => value.
    Split(' ', SSORT).
    Aggregate(
      RT.None,
      (current, token) => current | (Enum.TryParse(token, true, out RT result) ? result : throw Err.ThrowBadDef($"Invalid value {value}")));
}
