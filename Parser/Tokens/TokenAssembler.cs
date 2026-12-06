#pragma warning disable CA1710 // Identifiers should have correct suffix

namespace Parser.Tokens;

public sealed class TokenAssembler
{
  private readonly Collection<TokenRule> _rules;

  // Temp fields
  private TokenCollection? _tokens;
  private TokenRule? _rule;
  private int _constructed_items;
  private readonly Spec _spec;
  private TokenCollection _pass_list = [];
  private readonly TokenCollection _parent_list = [];

  public TokenAssembler (Collection<TokenRule> rules, Spec spec)
  {
    _rules = rules;
    _spec = spec;
  }
  public TokenAssembler (Spec spec)
  {
    spec.ThrowIfNull();
    _rules = spec.GroupTokenRules;
    _spec = spec;
  }
  private static void LogInfo (string message) => Log(MsgClass.BlueInfo, message, nameof(TokenAssembler));

  [MemberNotNull(nameof(_tokens), nameof(_rule))]
  private void Validate ()
  {
    _tokens.ThrowIfNull();
    _rule.ThrowIfNull();
  }
  public void Parse ()
  {

    Validate();
    if (_rule.GroupSequence.IsEmpty)
    {
      string? data = _rule.RuleStringData
        ?? throw new InvalidOperationException("No valid data in rule.");
      foreach (string item in data.Split([' ', '\t'], SSORT))
      {
        try { _rule.GroupSequence.Add(ChkToken.Parse(item, _spec)); }
        catch (ArgumentException ae) { Log(MsgClass.Error, $"{ae.Message}", this); }
      }
    }
  }
  private void Construct (int first_token_index, Collection<(TokenRef Piece, IToken Token)> tokens_to_assemble)
  {
    Validate();

    if (tokens_to_assemble.IsEmpty) return;

    _constructed_items++;

    ComplexToken complex_token = new()
    {
      Type = _rule.TypeToAssign,
      Children = [.. tokens_to_assemble.Select(i => i.Token)],
      Spec = _spec,
    };

    foreach (var (piece, token) in tokens_to_assemble)
    {
      if (token is Token tok)
      {
        tok.Parent = complex_token;
      }

      if (token is ComplexToken ct)
      {
        ct.Parent = complex_token;
      }

      if (piece is not TokenRef.Ignore)
      {
        complex_token.AddPieceType(piece, token);
      }
    }

    _parent_list.Add(complex_token);
    _tokens.Remove(first_token_index, tokens_to_assemble.Count);
    _tokens.Insert(first_token_index, complex_token);
  }
  private int ExecRule ()
  {
    Validate();
    Collection<(TokenRef Piece, IToken Token)> assembly = [];
    int first_token_index = -1;
    _constructed_items = 0;
    int node_index = 0, token_index = 0;
    bool allow_fail = false;

    while (true)
    {
      ChkToken? node = node_index >= _rule.GroupSequence.Count ? null : _rule.GroupSequence[node_index];
      IToken? token = token_index >= _tokens.Count ? null : _tokens[token_index];
      bool isMult = node?.TokenRule.HasFlag(RT.Mult) ?? false;
      bool isOpt = node?.TokenRule.HasFlag(RT.Opt) ?? false;
      allow_fail = isOpt || allow_fail;

      void reset_match ()
      {
        node_index = 0;
        assembly.Clear();
        first_token_index = -1;
      }

      if (node is null)
      {
        // End of sequence? Pass
        if (assembly.Count == 0)
        {
          LogInfo("Empty Construct Prevented");
        }
        else
        {
          Construct(first_token_index, assembly);
        }
        token_index = first_token_index == -1 ? token_index + 1 : first_token_index + 1;
        reset_match();
        continue;
      }
      // End of Tokens and all remaining are optional
      if (token is null && _rule.GroupSequence[node_index..].AllOptional)
      {
        Construct(first_token_index, assembly);
        token_index = first_token_index + 1;
        reset_match();
        continue;
      }
      // End of Tokens
      if (token is null)
      {
        reset_match();
        break;
      }
      if (node.IsStatisfiedBy(token, _spec))
      {
        if (first_token_index == -1)
          first_token_index = token_index;

        assembly.Add((node.AssignTo, token));

        if (isMult)
          allow_fail = true;
        else
          node_index++;
        token_index++;
        continue;
      }
      //else if (node.LookAround)
      //{
      //  if (node.Negative && !node.Equals(token) || node.Equals(token) && !node.Negative)
      //  {
      //    node_index++;
      //    token_index++;
      //    continue;
      //  }
      //  else
      //  {
      //    token_index = first_token_index + 1;
      //    reset_match();
      //    continue;
      //  }
      //}
      else if (allow_fail)
      {
        node_index++;
        allow_fail = false;
        continue;
      }
      else if (first_token_index != -1)
      {
        token_index = first_token_index + 1;
        reset_match();
        continue;
      }
      else
      {
        token_index++;
        reset_match();
        continue;
      }
    }
    return _constructed_items;
  }
  public TokenAssemblyResult Execute (IEnumerable<IToken> tokens)
  {
    _tokens = [.. tokens.Order()];
    _pass_list = [.. tokens];

    int recurseCounter = 0;
    int jumpRule = -1;

    bool wasInBlock () => jumpRule >= 0;
    bool hasMatched () => recurseCounter > 0;
    bool isInBlock () => _rule?.Type.HasFlag(RT.Recursive) ?? false;

    for (int r = 0; r < _rules.Count; r++)
    {
      _rule = _rules[r];
      _rule.ThrowIfNull();
      Parse();
      int times = 0;

      // We just entered a recursive block
      if (isInBlock() && !wasInBlock())
      {
        times += ExecRule();
        recurseCounter += times;
        jumpRule = r;
      }
      // We have been in a recursive block
      else if (isInBlock() && wasInBlock())
      {
        times += ExecRule();
        recurseCounter += times;
      }
      // We just exited a recursive block and we have matched at least once (restart)
      else if (!isInBlock() && wasInBlock() && hasMatched())
      {
        r = jumpRule - 1;
        recurseCounter = 0;
        continue;
      }
      // We just exited a recursive block and we have not matched (continue)
      else if (!isInBlock() && wasInBlock() && !hasMatched())
      {
        times += ExecRule();
        jumpRule = -1;
      }
      else
      {
        times += ExecRule();
      }

      if (times > 0)
        Log(MsgClass.BlueInfo, $"Rule {r} Executed {times} Times.", this);
      else
        Log(MsgClass.BlueInfo, $"Rule {r} Did not match any content.", this);

      if (wasInBlock() && hasMatched() && r + 1 == _rules.Count)
      {
        r = jumpRule - 1;
        recurseCounter = 0;
      }
    }

    Log(MsgClass.GreenInfo, "Token Assembly Complete", this);
    return new(_pass_list, _parent_list, _tokens);
  }

  public override string ToString () => $"TokenAssembler ({_spec.Name})";

}
