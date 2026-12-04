using System;

using Specification.INI;

namespace UnitTest;

public class INITests
{
  [Fact]
  public void INI_Constructor ()
  {
    INIDocument test = ["Section1"];
    test["Section1"].Set("key", "Section1_Value");
    Assert.Equal("Section1_Value", test["Section1"]["key"]);
    _ = Assert.Single(test["Section1"]);
  }

  [Theory]
  [InlineData(Helper.Default, "ini")]
  public void ParserInit (string file, string spec_key)
  {
    var lib = Library.InitializeLibrary(AppDomain.CurrentDomain);
    string file_text = File.ReadAllText(Helper.GitDir + file);
    Spec spec = lib[spec_key];

    (OpStatus status, DataStore data) = XParser.ParseData(spec, file_text);

    Assert.True(status.IsPass);
    Assert.NotNull(data["result"]);
  }

  [Theory]
  [InlineData(Helper.Default, "ini")]
  public void ParserTypeInit (string file, string spec_key)
  {
    var lib = Library.InitializeLibrary(AppDomain.CurrentDomain);
    string file_text = File.ReadAllText(Helper.GitDir + file);
    Spec spec = lib[spec_key];

    (OpStatus status, DataStore data) = XParser.ParseData(spec, file_text);

    Assert.True(status.IsPass);
    _ = Assert.IsType<INIDocument>(data["result"]);
  }

  [Theory]
  [InlineData(Helper.Default, "ini")]
  public void ParserTypeInit_Sections (string file, string spec_key)
  {
    var lib = Library.InitializeLibrary(AppDomain.CurrentDomain);
    string file_text = File.ReadAllText(Helper.GitDir + file);
    Spec spec = lib[spec_key];

    (OpStatus status, DataStore data) = XParser.ParseData(spec, file_text);

    Assert.True(status.IsPass);
    INIDocument doc = Assert.IsType<INIDocument>(data["result"]);
    Assert.Equal(2, doc.Count);
  }
}
