using Specification.IPL;

namespace UnitTest;

public class IPLTests
{
  [Theory]
  [InlineData("<STX><ESC>P;<ESC>C;E3;F3;<ETX>\n<STX>H2;o200,399;c20;l2;w2;d3,string me;<ETX>")]
  public void IPL_ParseTest (string initial_string)
  {
    (OpStatus status, DataStore data) = XParser.ParseData(Definition.Spec, initial_string);
    Assert.False(status.IsFail, "Status was a failure condition.");
    Assert.Contains("initial", data.Keys);
    Assert.Contains("text", data.Keys);
    Assert.Equal(10, (data["commands"] as IList<object>)?.Count);
    Assert.Equal("E", (data["commands"] as IList<CommandDataSet>)?[2].CmdLetter);
  }

  [Theory]
  [InlineData(@"ParserLib\Specification.IPL\Samples\6458 Batch.txt")]
  public void IPL_ParseTestFull (string label_file)
  {
    (OpStatus status, DataStore data) = XParser.ParseFile(Definition.Spec, Helper.GitDir + label_file);
    Assert.True(status.IsPass);
    Assert.Contains("initial", data.Keys);
    Assert.Contains("text", data.Keys);
    Assert.Contains("textparts", data.Keys);
    Assert.Contains("tokens", data.Keys);
    Assert.Contains("nodes", data.Keys);

    //Collection<CommandDataSet> objs = [.. objects];
    //Assert.Equal("c", objs[0].CmdLetter);
    //Assert.Equal("P", objs[1].CmdLetter);
    //Assert.True(objs[0].IsEscaped);
  }

  [Theory]
  [InlineData("", true)]
  [InlineData(null, false)]
  public void IPL_ParseFailure (object? initial, bool pass)
  {
    (OpStatus status, DataStore _) = XParser.ParseData(Definition.Spec, initial);
    Assert.Equal(pass, status.IsPass);
  }
}
