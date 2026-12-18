#pragma warning disable IDE1006 // Naming Styles

using System.Linq;

using Common.Extensions;

namespace UnitTest;

public class CommonTests
{
  [Theory]
  [InlineData("\u0000\u0010\u000B")]
  public void CharDisplayTest (string data)
  {
    string result = data.ToString(true);
    Assert.Equal("␀␐␋", result);
  }

  [Fact]
  public void IEnumerableTest ()
  {
    IEnumerable<int> enumerable_int = [1, 2, 3];
    Collection<int> collection_int = [.. enumerable_int];

    IEnumerable<int> enum_from_collection = collection_int;

    IEnumerable<object> and_now_to_object = enum_from_collection.Cast<object>();

    Collection<object> modify_me_1 = [.. and_now_to_object];
    Collection<int> modify_me_2 = (Collection<int>) enum_from_collection;

    modify_me_1.Add(4);
    modify_me_2.Add(4);

    if (collection_int is not IEnumerable<object>)
    {
      //Assert.Fail("Collection<int> is not IEnumerable<object>");
    }
    if (enumerable_int.Cast<object>() is null)
    {
      Assert.Fail("IEnumerable<int> Could not cast to IEnumerable<object>");
    }
    if (enum_from_collection.Cast<object>() is null)
    {
      Assert.Fail("Collection<int> Could not cast to IEnumerable<object>");
    }

    Assert.Equal(3, enumerable_int.ICount);
    Assert.Equal(4, enum_from_collection.ICount);
    Assert.Equal(4, collection_int.Count);
    Assert.Equal(4, modify_me_1.Count);
    Assert.Equal(4, modify_me_2.Count);
  }

  [Theory]
  [InlineData(new byte[] { 0, 16, 5, 0 }, 0x00100500, true)]
  [InlineData(new byte[] { 0, 16, 5, 0 }, 0x00051000, false)]
  public void SpanToInt (byte[] v, int value, bool big_endian) => Assert.Equal(value, v.ToInt32(big_endian));

  [Theory]
  [InlineData("ParserLib\\Specification.XML\\Samples\\operation.xml")]
  public void TestXML (string path)
  {
    string content = File.ReadAllText(Helper.GitDir + path);

    var m_tokenizer = new MatchTokenizer() { Rules = StandardRuleSets.XMLTokenRuleSet };
    var c_tokenizer = new CaptureTokenizer() { Rules = StandardRuleSets.XMLTokenRuleSet };

    Assert.NotNull(m_tokenizer);
    Assert.NotNull(c_tokenizer);

    var m_tokens = m_tokenizer.Tokenize(content);
    var c_tokens = c_tokenizer.Tokenize(content);

    Assert.NotNull(m_tokens);
    Assert.NotNull(c_tokens);
  }

  [Theory]
  [InlineData("\"\\\\\\d\"")]
  public void RecursiveReplaceJSON (string path)
  {
    string content = path.JSONEscaped;
    Assert.Equal("\\\"\\\\\\\\\\\\d\\\"", content);
  }
}
