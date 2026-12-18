#pragma warning disable CA1710 // Identifiers should have correct suffix

namespace Parser.Tokens;

public sealed class ComplexToken : IMultiToken
{
  private readonly Collection<IToken> _children = [];
  private readonly Dictionary<TokenRef, OneOrMany<IToken>> _token_pieces = [];

  public string Delim { get; init; } = " ";
  public string Content => (this as IMultiToken).Content;

  public OneOrMany<IToken> this[TokenRef piece]
  {
    get
    {
      if (piece.HasFlag(TokenRef.Inherit))
      {
        piece = piece.RemoveBit<TokenRef>(TokenRef.Inherit);
      }

      if (piece != GetListID(piece))
      {
        piece = GetListID(piece);
      }

      if (_token_pieces.TryGetValue(piece, out var value))
      {
        return value;
      }

      return new();
    }
  }

  public IList<IToken> Children => _children;
  public IDictionary<TokenRef, IToken> TokenPieces => (IDictionary<TokenRef, IToken>) _token_pieces;

  public string Type { get; set; } = "None";

  public int Index => _children.IsNotEmpty ? _children[0].Index : DNE;

  public bool HasHeaderLine => true;

  void IMultiToken.Add (IToken token) => Add(TokenRef.Value, token);

  public void Add (TokenRef piece, IToken token)
  {
    bool inherit = false;

    if (piece.HasFlag(TokenRef.Inherit))
    {
      inherit = true;
      piece = piece.RemoveBit<TokenRef>(TokenRef.Inherit);
    }

    if (piece != GetListID(piece))
    {
      piece = GetListID(piece);
    }

    if (inherit)
    {
      _children.Add(token);
      foreach (var (ptype, tokens) in _token_pieces)
      {
        Add(ptype, tokens.Values);
      }
      return;
    }

    _children.Add(token);
    if (_token_pieces.TryGetValue(piece, out OneOrMany<IToken>? entry))
    {
      entry.Add(token);
    }
    else
    {
      _token_pieces[piece] = new(token);
    }
  }
  public void Add (TokenRef piece, IEnumerable<IToken> tokens)
  {
    foreach (var token in tokens)
    {
      Add(piece, token);
    }
  }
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

  public int CompareTo (IIndexSortable? other) => Index.CompareTo(other?.Index);
  public void Print (int indent)
  {
    //TODO: Finish Print(int);
  }
  string ISerializable.Serialize () => Children.Select(c => c.Serialize()).TextJoin(Delim);
  int IComparable.CompareTo (object? obj) => obj is IIndexSortable iis ? CompareTo(iis) : -1;
}

/*
/// <summary>A token made up of other tokens that have roles within this one.</summary>
public sealed class ComplexToken : IMultiToken
{
  public string Delim { get; init; } = " ";
  private readonly Dictionary<TokenRef, OneOrMany<IToken>> _token_pieces = [];
  /// <summary>The dictionary of tokens making up this complex token.</summary>
  public Dictionary<TokenRef, OneOrMany<IToken>> TokenPieces
  {
    init => _token_pieces = [.. value];
    get => [.. _token_pieces];
  }
  public Dictionary<string, IToken> CustomProperties { get; } = [];
  public OneOrMany<IToken> this[TokenRef piece_type]
  {
    get => _token_pieces[piece_type];
    set => _token_pieces[piece_type] = value;
  }

  public IToken? Name => GetPiece(TokenRef.Name);
  public IToken? ObjType => GetPiece(TokenRef.Type);
  /// <summary>Value is simply the first item in the ValueList.</summary>
  public IToken? Value => Values?.Count > 0 ? Values.Value : null;
  public IToken? Left => GetPiece(TokenRef.Left);
  public IToken? Right => GetPiece(TokenRef.Right);
  public IToken? Center => GetPiece(TokenRef.Center);
  public OneOrMany<IToken>? AddFlags => GetPieces(TokenRef.AddFlagList);
  public OneOrMany<IToken>? SubFlags => GetPieces(TokenRef.SubFlagList);
  public OneOrMany<IToken>? Properties => GetPieces(TokenRef.PropertyList);
  public OneOrMany<IToken>? Parameters => GetPieces(TokenRef.ParameterList);
  public OneOrMany<IToken>? Statements => GetPieces(TokenRef.StatementList);
  public OneOrMany<IToken>? Values => GetPieces(TokenRef.ValueList);

  public string Content => Children.Select(i => i.Content).TextJoin(Delim);
  public IReadOnlyCollection<TokenRef> PiecesPresent => [.. _token_pieces.Keys.Where(kvp => kvp.IsUsed(_token_pieces))];
  public string Type { get; set; } = SE;
  public bool HasType => Type.IsNotEmpty && !Type.Like("None") && !Type.Like("-");
  public IToken? Parent { get; set; }
  public IList<IToken> Children { get; init; } = [];
  public int Index => Children.Count > 0 ? Children[0].Index : -1;
  public int CompareTo (IIndexSortable? other) => Index.CompareTo(other?.Index);
  public bool Equals (IToken? other) => other is ComplexToken ct && Children.SequenceEqual(ct.Children);
  public IToken? GetPiece (TokenRef piece_type) => _token_pieces.TryGetValue(GetListID(piece_type), out IToken? value) ? value : null;
  public OneOrMany<IToken>? GetPieces (TokenRef piece_type) => _token_pieces.TryGetValue(GetListID(piece_type), out IToken? value) && value is IMultiToken multi ? new(multi.Children.Cast<IToken>()) : null;
  public string? GetPieceContent (TokenRef piece_type) => _token_pieces.TryGetValue(GetListID(piece_type), out IToken? value) ? value.Content : null;
  public bool HasPieceType (TokenRef piece_type) => piece_type.IsUsed(_token_pieces);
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
  public void AddPieceType (TokenRef piece_type, IToken token)
  {
    if (!HasListID(piece_type))
    {
      SetPieceType(piece_type, token);
      return;
    }
    if (!HasPieceType(piece_type))
    {
      OneOrMany<IToken> new_list = new(token);
      SetPieceType(GetListID(piece_type), new_list);
      SetPieceType(piece_type, new_list);
      return;
    }

    IToken piece = GetPiece(piece_type)!;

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

    foreach (IToken token in tokens)
    {
      AddPieceType(piece_type, token);
    }
  }
  private void SetPieceType (TokenRef piece_type, OneOrMany<IToken> token) => _token_pieces[piece_type] = token;
  public override bool Equals (object? obj) => obj is IToken ct && Equals(ct);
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

  IList<Nodes.IToken> IMultiToken.Children => [.. Children.Cast<IToken>()];

  /// <summary>Calls the action on every piece in this token.</summary>
  /// <param name="action">The action to call.</param>
  /// <remarks>This will not call both Value and ValueList. It chooses based on the quantity of the list.</remarks>
  private void EachPart (Action<KeyValuePair<string, dynamic?>> action)
  {
    foreach (KeyValuePair<string, dynamic?> part in Parts.Where(k => k.Value is not null))
    {
      if (part.Key.Like("Value") && (part.Value is not IEnumerable<IToken> tc || tc.ICount == 1))
      {
        action(part);
      }
      else if (part.Key.Like("ValueList") && (part.Value is IEnumerable<IToken> tc2 && tc2.ICount > 1))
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
      if (kvp.Value is IToken tok)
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
      (kvp.Value is IEnumerable<IToken> tc && tc.IsEmpty) ||
      (kvp.Key is "Value" && multiple_values) ||
      (kvp.Key is "ValueList" && !multiple_values))
      {

      }
      else if (kvp.Value is IEnumerable<IToken> tokens)
      {
        string result = $"{tokens.ICount} Tokens\n";

        foreach (IToken item in tokens)
        {
          result += new string(' ', indent);
          result += item.ToString(indent + 2);
        }
        temp += result;
      }
      else
      {
        temp += $"\n{indent2}{kvp.Key} = {kvp.Value.ToString(spCount + 2)}";
      }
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
  string ISerializable.Serialize () => Children.Select(c => c.Serialize()).TextJoin(Delim);
  int IComparable.CompareTo (object? obj) => obj is IIndexSortable iis ? CompareTo(iis) : -1;
  void IMultiToken.Add (IToken token) => Children.Add(token);
}
*/
