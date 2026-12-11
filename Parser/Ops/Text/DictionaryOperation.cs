namespace Parser.Ops.Text;

public class DictionaryOperation (RegexOptions options, bool fullMatchText, RxS? full_match_fail) : Operation
{
  protected Regex OpRegex => new(RegexList.Combined, options);
  protected Regex OpRegexFail => full_match_fail is null ? OpRegex : new(full_match_fail, options);
  /// <summary>The input key.</summary>
  [OperationAttributeName("input_var")]
  [AllowNull]
  public string InputKey { get; set; }
  /// <summary>The output key,</summary>
  [OperationAttributeName("output_var")]
  [AllowNull]
  public string OutputKey { get; set; }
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
        if (fullMatchText && mdds.Count > 1)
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
      if (result.Count != list.Count() && fullMatchText)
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
