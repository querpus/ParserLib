using System.Diagnostics.CodeAnalysis;

using Specification.JSON;

namespace UnitTest;

public class JSONTests
{
  [Theory]
  [InlineData(@"ParserLib\Specification.JSON\Schemas\Terminal Settings.json")]
  public void JSON_FunctionalTest (string file)
  {
    string content = File.ReadAllText(Helper.GitDir + file);
    (OpStatus status, DataStore data) = XParser.ParseData(Definition.Spec, content);

    if (status.IsFail)
    {
      Assert.Fail("Operation failed");
    }
    Assert.True(data.Keys.Count > 3);
  }
  [StringSyntax("Json")]
  private const string Json = "{'key':'value','key2':'value2'}";

  [Theory]
  [InlineData(Json)]
  public void JSON_FunctionalTest2 (string content)
  {
    (OpStatus status, DataStore data) = XParser.ParseData(Definition.Spec, content);

    if (status.IsFail)
    {
      Assert.Fail("Operation failed");
    }
    Assert.True(data.Keys.Count > 3);
  }
}
