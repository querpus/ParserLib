#pragma warning disable CA1710 // Identifiers should have correct suffix

namespace Parser.Tokens;

public sealed class Token : IExtToken
{
  public string Delim { get; init; } = " ";
  public TokenRef? AssignTo { get; set; }
  public required Spec Spec { get; init; }
  public string Content { get; set; } = SE;
  // Calculated Properties
  public int LastPosition => Index + Length - 1;
  public int Length => Content.Length;
  public int Index { get; init; }
  public string Type { get => field.IsEmpty ? field = "None" : field; set; }
  public IExtToken? Parent { get; set; }
  public bool HasType => Type is not null;

  string Nodes.IToken.Type => Type;

  bool IPrintable.HasHeaderLine => false;

  int IComparable.CompareTo (object? other) => CompareTo(other is IIndexSortable isort ? isort : null);
  public override string ToString () => $"{Type} : {Content}";
  public string ToString (int indent) => $"{Type} : {Content}";
  public void Print (int indent)
  {
    LogPart(MsgClass.BlueValue, $"{Type}");
    LogPart(MsgClass.Warning, " : ");
    LogPart(MsgClass.GreenInfo, ((IExtToken) this).ContentNoNewLine.ToString(true));
  }
  public override bool Equals (object? obj) => obj is IExtToken rt && Equals(rt);
  public override int GetHashCode () => HashCode.Combine(Content, Index, Type);
  public int CompareTo (IIndexSortable? other) => Index.CompareTo(other?.Index);
  public bool Equals (IExtToken? other) => GetHashCode() == other?.GetHashCode();
  public string Serialize () => Content;
  public static bool operator == (Token left, IExtToken right) => left is null ? right is null : left.Equals(right);
  public static bool operator != (Token left, IExtToken right) => !(left == right);
  public static bool operator < (Token left, IExtToken right) => left is null ? right is not null : left.CompareTo(right) < 0;
  public static bool operator <= (Token left, IExtToken right) => left is null || left.CompareTo(right) <= 0;
  public static bool operator > (Token left, IExtToken right) => left?.CompareTo(right) > 0;
  public static bool operator >= (Token left, IExtToken right) => left is null ? right is null : left.CompareTo(right) >= 0;
}
