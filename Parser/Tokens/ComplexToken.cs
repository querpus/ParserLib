#pragma warning disable CA1710 // Identifiers should have correct suffix

using Parser.Nodes;

namespace Parser.Tokens;

/// <summary>A token made up of other tokens that have roles within this one.</summary>
public sealed class ComplexToken : IExtToken, IMultiToken
{
  public string Delim { get; init; } = " ";
  private readonly Dictionary<TokenRef, IExtToken> _token_pieces = [];
  public TokenRef? AssignTo { get; set; }
  /// <summary>The dictionary of tokens making up this complex token.</summary>
  public Dictionary<TokenRef, IExtToken?> TokenPieces
  {
    init => _token_pieces = [.. value];
    get => [.. _token_pieces];
  }
  public Dictionary<string, IExtToken> CustomProperties { get; } = [];
  public IExtToken this[TokenRef piece_type]
  {
    get => _token_pieces[piece_type];
    set => _token_pieces[piece_type] = value;
  }

  public IExtToken? Name => GetPiece(TokenRef.Name);
  public IExtToken? ObjType => GetPiece(TokenRef.Type);
  /// <summary>Value is simply the first item in the ValueList.</summary>
  public IExtToken? Value => Values?.Count > 0 ? Values[0] : null;
  public IExtToken? Left => GetPiece(TokenRef.Left);
  public IExtToken? Right => GetPiece(TokenRef.Right);
  public IExtToken? Center => GetPiece(TokenRef.Center);
  public ImmutableList<IExtToken>? AddFlags => GetPieces(TokenRef.AddFlagList);
  public ImmutableList<IExtToken>? SubFlags => GetPieces(TokenRef.SubFlagList);
  public ImmutableList<IExtToken>? Properties => GetPieces(TokenRef.PropertyList);
  public ImmutableList<IExtToken>? Parameters => GetPieces(TokenRef.ParameterList);
  public ImmutableList<IExtToken>? Statements => GetPieces(TokenRef.StatementList);
  public ImmutableList<IExtToken>? Values => GetPieces(TokenRef.ValueList);

  public string Content => Children.Select(i => i.Content).TextJoin(Delim);
  public IReadOnlyCollection<TokenRef> PiecesPresent => [.. _token_pieces.Keys.Where(kvp => kvp.IsUsed(_token_pieces))];
  public string Type { get; set; } = SE;
  public bool HasType => Type.IsNotEmpty && !Type.Like("None") && !Type.Like("-");
  public IExtToken? Parent { get; set; }
  public IList<IExtToken> Children { get; init; } = [];
  public int Index => Children.Count > 0 ? Children[0].Index : -1;
  public int CompareTo (IIndexSortable? other) => Index.CompareTo(other?.Index);
  public bool Equals (IExtToken? other) => other is ComplexToken ct && Children.SequenceEqual(ct.Children);
  public IExtToken? GetPiece (TokenRef piece_type) => _token_pieces.TryGetValue(GetListID(piece_type), out IExtToken? value) ? value : null;
  public ImmutableList<IExtToken>? GetPieces (TokenRef piece_type) => _token_pieces.TryGetValue(GetListID(piece_type), out IExtToken? value) && value is IMultiToken multi ? [.. multi.Children.Cast<IExtToken>()] : null;
  public string? GetPieceContent (TokenRef piece_type) => _token_pieces.TryGetValue(GetListID(piece_type), out IExtToken? value) ? value.Content : null;
  public bool HasPieceType (TokenRef piece_type) => piece_type.IsUsed(_token_pieces);
  public bool HasPieceTypes (TokenRef[] piece_types) => piece_types.All(p => p.IsUsed(_token_pieces));
  private static TokenRef GetListID (TokenRef itemID) => itemID switch
  {
    TokenRef.Value => TokenRef.ValueList,
    TokenRef.Property => TokenRef.PropertyList,
    TokenRef.Statement => TokenRef.StatementList,
    TokenRef.Parameter => TokenRef.ParameterList,
    TokenRef.AddFlag => TokenRef.AddFlagList,
    TokenRef.SubFlag => TokenRef.SubFlagList,
    _ => itemID
  };
  private static bool HasListID (TokenRef itemID) => itemID != GetListID(itemID);
  public void AddPieceType (TokenRef piece_type, IExtToken token)
  {
    if (!HasListID(piece_type))
    {
      SetPieceType(piece_type, token);
      return;
    }
    if (!HasPieceType(piece_type))
    {
      TokenCollection new_list = [token];
      SetPieceType(GetListID(piece_type), new_list);
      SetPieceType(piece_type, new_list);
      return;
    }

    IExtToken piece = GetPiece(piece_type)!;

    if (piece is TokenCollection tc)
    {
      if (tc.Count == 0)
      {
        TokenCollection new_list = [token];
        SetPieceType(GetListID(piece_type), new_list);
        SetPieceType(piece_type, new_list);
      }
      else
      {
        tc.Add(token);
      }
    }
    else
    {
      TokenCollection new_list = [piece, token];
      SetPieceType(GetListID(piece_type), new_list);
      SetPieceType(piece_type, new_list);
    }
  }
  public void AddPiecesToType (TokenRef piece_type, TokenCollection tokens)
  {
    if (tokens is null || tokens.Count == 0)
      return;

    foreach (IExtToken token in tokens)
    {
      AddPieceType(piece_type, token);
    }
  }
  private void SetPieceType (TokenRef piece_type, IExtToken token) => _token_pieces[piece_type] = token;
  public override bool Equals (object? obj) => obj is IExtToken ct && Equals(ct);
  public override int GetHashCode () => _token_pieces.GetHashCode();
  public static bool operator == (ComplexToken left, ComplexToken right) => left is null ? right is null : left.Equals(right);
  public static bool operator != (ComplexToken left, ComplexToken right) => !(left == right);
  public static bool operator < (ComplexToken left, ComplexToken right) => left is null ? right is not null : left.CompareTo(right) < 0;
  public static bool operator <= (ComplexToken left, ComplexToken right) => left is null || left.CompareTo(right) <= 0;
  public static bool operator > (ComplexToken left, ComplexToken right) => left?.CompareTo(right) > 0;
  public static bool operator >= (ComplexToken left, ComplexToken right) => left is null ? right is null : left.CompareTo(right) >= 0;

  private Dictionary<string, dynamic?> Parts => new()
  {
    ["Name"] = Name,
    ["Type"] = ObjType,
    ["Value"] = Value,
    ["Left"] = Left,
    ["Center"] = Center,
    ["Right"] = Right,
    ["AddFlagList"] = AddFlags,
    ["SubFlagList"] = SubFlags,
    ["ParameterList"] = Parameters,
    ["PropertyList"] = Properties,
    ["ValueList"] = Values,
    ["StatementList"] = Statements,
  };

  public required Spec Spec { get; init; }

  string Nodes.IToken.Content => Content;

  bool IPrintable.HasHeaderLine => true;

  IList<Nodes.IToken> IMultiToken.Children => [.. Children.Cast<IExtToken>()];

  /// <summary>Calls the action on every piece in this token.</summary>
  /// <param name="action">The action to call.</param>
  /// <remarks>This will not call both Value and ValueList. It chooses based on the quantity of the list.</remarks>
  private void EachPart (Action<KeyValuePair<string, dynamic?>> action)
  {
    foreach (KeyValuePair<string, dynamic?> part in Parts.Where(k => k.Value is not null))
    {
      if (part.Key.Like("Value") && (part.Value is not TokenCollection tc || tc.Count == 1))
      {
        action(part);
      }
      else if (part.Key.Like("ValueList") && (part.Value is TokenCollection tc2 && tc2.Count > 1))
      {
        action(part);
      }
      else if (part.Key.Like(["StatementList", "PropertyList", "AddFlagList", "SubFlagList", "ParameterList", "Left", "Right", "Center", "Type", "Name"]))
      {
        action(part);
      }
    }
  }

  public override string ToString () => ToString(0);
  public void Print (int indent)
  {
    string sp = new(' ', indent);
    LogPart(MsgClass.BlueValue, Type);
    EachPart(kvp =>
    {
      if (kvp.Value is IExtToken tok)
      {
        NewLine();
        LogPart(MsgClass.Hidden, sp);
        LogPart(MsgClass.GreenInfo, kvp.Key);
        LogPart(MsgClass.Warning, " : ");
        tok.Print(indent + 2);
      }
    });
  }
  public string ToString (int indent)
  {
    static string sp (int i) => new(' ', i);
    int spCount = indent + 2;
    string indent2 = $"{sp(spCount)}";

    string temp = $"{Type}";

    bool multiple_values = Values?.Count > 1;

    EachPart(kvp =>
    {
      if (kvp.Value is null ||
      (kvp.Value is TokenCollection tc && tc.IsEmpty) ||
      (kvp.Key is "Value" && multiple_values) ||
      (kvp.Key is "ValueList" && !multiple_values))
      {
        return;
      }

      temp += $"\n{indent2}{kvp.Key} = {kvp.Value.ToString(spCount + 2)}";
    });
    return temp;
  }

  public object Clone () => new ComplexToken()
  {
    Spec = Spec,
    TokenPieces = [.. _token_pieces],
    Children = [.. Children],
    Type = Type,
  };
  string ISerializable.Serialize () => Children.Select(c => c.Serialize()).TextJoin("");
  int IComparable.CompareTo (object? obj) => obj is IIndexSortable iis ? CompareTo(iis) : -1;
  void IMultiToken.Add (Nodes.IToken token) => Children.Add((IExtToken) token);
}
