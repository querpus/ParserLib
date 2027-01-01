namespace Parser.Ops.Text;

[OperationElementName("MakeDictionary")]
public class DictionaryOperation : Operation
{
  public IEnumerable<string> RegexOptions { get; set; } = [];

  private readonly RegexOptions _options;
  private readonly bool _fullMatchText;
  private readonly RxS? _full_match_fail;

  protected Regex OpRegex => new(RegexList.Combined, _options);
  protected Regex OpRegexFail => _full_match_fail is null ? OpRegex : new(_full_match_fail, _options);
  /// <summary>The input key.</summary>
  [OperationProperty("input_var", "Input Key")]
  public string? InputKey { get; set; }
  /// <summary>The output key,</summary>
  [OperationProperty("output_var", "output Key")]
  public string? OutputKey { get; set; }
  public required RxSCollection RegexList { get; init; } = [];
  protected override void Execute ()
  {
    if (Data[InputKey] is string s)
    {
      Data[OutputKey] = OpRegex.Matches(s).ToMDDCollection();
      Status = OpStatus.Pass;
    }
    else if (Data[InputKey] is IEnumerable<string> list)
    {
      Collection<MatchDataSet> result = [];
      foreach (string part in list)
      {
        MatchDataCollection mdds = OpRegex.Matches(part).ToMDDCollection();
        if (_fullMatchText && mdds.Count > 1)
        {
          Match m = OpRegexFail.Match(part);
          if (m.Success)
            result.Add(new MatchDataSet(m));
        }
        else
        {
          result.AddRange(mdds);
        }
      }
      if (result.Count != list.ICount && _fullMatchText)
      {
        Log(MsgClass.Error, $"Not all input strings matched. Expected {list.Count()}, got {result.Count}.", this);
      }

      Status = OpStatus.Pass;
      Data[OutputKey] = result;
    }
    else
    {
      throw Err.ThrowBadInput("string or IEnumerable<string>", Data[InputKey].TypeName);
    }
  }

  public override string ToString ()
  {
    string result = SE;

    result += $"DictionaryOperation: {RegexList.Count} Regexes";

    return result;
  }
}
