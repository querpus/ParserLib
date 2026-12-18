//#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
#pragma warning disable IDE0059 // Unnecessary assignment of a value

using System.Collections.Frozen;

using Common.RegExp;

namespace Common.Extensions;

/// <summary>Extensions for string objects.</summary>
public static class StringExtensions
{
  /// <summary>String Extensions</summary>
  /// <param name="text">The input string.</param>
  extension(string? text)
  {
    /// <summary>Shorthand for case sensitive ordinal comparison.</summary>
    /// <param name="other">The text to compare to.</param>
    /// <returns><see langword="true"/> if the values match, otherwise <see langword="false"/></returns>
    public bool Is (string? other) => (text.IsEmpty && other.IsEmpty) || (text?.Equals(other, SCO) ?? false);
    public bool IsAny (IEnumerable<string> other) => (text.IsEmpty && other.IsEmpty) || text.Any(Is, other);
    public string Remove (string regex, RegexOptions options = RegexOptions.None) => text is null ? SE : Regex.Replace(text, regex, SE, options);
    public string Remove (int changed_pos, int changed_length) => text is null ? SE : text.Replace(changed_pos, changed_length);
    public string RemoveChars (string chars) => new(text?.Where(item => !chars.Contains(item, SCO)).ToArray());
    public string RemoveAllButChars (string chars) => new(text?.Where(item => chars.Contains(item, SCO)).ToArray());
    public string RemoveAll (string regex, RegexOptions options = RegexOptions.None)
    {
      string result = text ?? string.Empty;

      while (Regex.IsMatch(result, regex))
        result = result.Remove(regex, options);

      return result;
    }
    /// <summary>Removes all null characters from the string.</summary>
    /// <returns>The input string with all null characters removed.</returns>
    public string RemoveNulls () => text?.Replace("\0", "", SCO) ?? string.Empty;
    public string Replace (int changed_pos, int changed_length, string replacement = EmptyString)
    {
      if (text is null)
        return string.Empty;

      ArgumentOutOfRangeException.ThrowIfNegative(changed_pos);
      ArgumentOutOfRangeException.ThrowIfNegative(changed_length);

      return text.PreReplace(changed_pos) + replacement + text.PostReplace(changed_pos, changed_length);
    }
    public string Replace (IEnumerable<string> lfs, IEnumerable<string> rws)
    {
      Collection<string> lfsc = [.. lfs];
      Collection<string> rwsc = [.. rws];

      if (text is null)
        return string.Empty;

      if (lfsc.Count != rwsc.Count)
        throw new ArgumentException("lfs and rws must be equal in size.", nameof(rws));

      for (int i = 0; i < lfsc.Count; i++)
      {
        string lf = lfsc[i];
        string rw = rwsc[i];

        text = text.Replace(lf, rw, SCO);
      }
      return text;
    }
    public string Replace (ReplaceNode node, RegexOptions options = ROIPW) => node?.ReplaceRegex(text ?? SE, options) ?? SE;
  }
  private static readonly FrozenSet<ReplaceNode> JSONReplaces = [("\r\n", @"\n"), ("\r", @"\n"), ("\n", @"\n"), ("\"", "\\\""), (@"\", "\\\\")];
  private static readonly FrozenSet<ReplaceNode> XMLReplaces = [("&", "&amp;"), ("\"", "&quot;"), ("'", "&apos;"), ("<", "&lt;"), (">", "&gt;")];
  extension(string text)
  {
    public string FormatControlChars (bool replace_line_endings = false)
    {
      foreach (var (control, display) in Chars.ReplaceList)
      {
        if (!replace_line_endings && control.IsLineEnding)
          continue;

        text = text.Replace(control, display);
      }
      return text;
    }
    public bool IsAlphanumeric => text.All(item => item.IsAlphanumeric());
    public bool IsControl => text.All(item => item.IsCtrl);
    /// <summary>Checks to see if the string contains only whitespace.</summary>
    /// <remarks>This is <see langword="true"/> if the string is empty, but <see langword="false"/> if the string is <see langword="null"/>.</remarks>
    public bool IsWhitespace => text?.All(item => item.IsWhitespace()) ?? false;
    public bool IsNumber => decimal.TryParse(text, out decimal _);
    public int LastIndexOfAny (IEnumerable<string> checkFor, int startAt, StringComparison sc, out int found_len)
    {
      found_len = DNE;

      if (text.IsEmpty || checkFor?.IsEmpty != false)
        return DNE;

      int index = DNE;

      foreach (string item in checkFor)
      {
        if (item.IsEmpty)
          continue;

        int cur = text.LastIndexOf(item, startAt, sc);

        if (index == DNE || (cur > index && cur != DNE))
        {
          index = cur;
          found_len = item.Length;
        }
      }

      return index;
    }
    public int FirstIndexOfAny (IEnumerable<string> checkFor, int startAt, StringComparison sc, out int found_len)
    {
      found_len = DNE;

      if (text.IsEmpty || checkFor?.IsEmpty != false)
        return DNE;

      int index = DNE;

      foreach (string item in checkFor)
      {
        if (item.IsEmpty)
          continue;

        int cur = text.IndexOf(item, startAt, sc);

        if (index == DNE || (cur < index && cur != DNE))
        {
          index = cur;
          found_len = item.Length;
        }
      }

      return index;
    }
    public int ContainsCount (string checkFor, StringComparison sc = SCO)
    {
      if (text is null || checkFor is null || text.Length == 0 || checkFor.Length == 0)
        return 0;

      int count = 0;
      int pos = DNE;
      do
      {
        pos = text.IndexOf(checkFor, pos == DNE ? 0 : pos, sc);
        if (pos != DNE)
        {
          count++;
          pos++;
        }
      } while (pos != DNE);
      return count;
    }
    public int ContainsCount (IList<string> checkForAny, StringComparison sc = SCO)
    {
      if (text is null || checkForAny is null || text.Length == 0 || checkForAny.Count == 0)
        return 0;

      int count = 0;
      int pos = DNE;
      do
      {
        pos = text.FirstIndexOfAny(checkForAny, pos == DNE ? 0 : pos, sc, out int found_len);
        if (pos != DNE)
        {
          count++;
          pos += found_len;
        }
      } while (pos != DNE);
      return count;
    }
    public int? ToInt () => int.TryParse(text, out int value) ? value : null;
    public int ToInt (int valueIfNotParsable) => int.TryParse(text, out int value) ? value : valueIfNotParsable;
    public decimal? ToDecimal () => decimal.TryParse(text, out decimal value) ? value : null;
    public bool? ToBool () => bool.TryParseLoose(text, out bool? value) ? value.Value : null;
    public bool ToBool (bool valueIfNotParsable) => bool.TryParseLoose(text, out bool? value) ? value.Value : valueIfNotParsable;
    public bool ValidateWithRegex ([SS("regex")] string validation_expression, RegexOptions options = RegexOptions.None)
    {
      MatchCollection matches = Regex.Matches(text, validation_expression, options);
      return matches.Count == 1 && matches[0].Length == text?.Length;
    }
    public DateTime? ToDateTime () => DateTime.TryParse(text, out DateTime value) ? value : null;
    public TimeSpan? ToTimeSpan () => TimeSpan.TryParse(text, out TimeSpan value) ? value : null;
    public Collection<string> Expand () => [.. text.Select(item => item.ToString())];
    public string Remove (Match match) => text is null ? SE : match is null ? text : text.Remove(match.Index, match.Length);
    public string Remove (Pos pos) => text is null ? SE : pos.IsNull ? text : text.Remove(pos.Start, pos.Length);
    public string Replace (Match match, string replaceWith)
    {
      if (text is null)
        return SE;

      if (match is null || match.Length == 0)
        return text;

      text = text.Remove(match.Index, match.Length);
      text = text.Insert(match.Index, replaceWith);
      return text;
    }
    public string Replace (IEnumerable<string> lookFor, string replaceWith)
    {
      if (text is null)
        return SE;
      if (lookFor is null)
        return text;
      foreach (string lf in lookFor)
        text = text.Replace(lf, replaceWith, SCO);
      return text;
    }
    public string XMLSafe => XMLReplaces.ReplaceByNodes(text, SCO);
    public string JSONEscaped
    {
      get
      {
        string temp = text;
        for (int i = 0; i < JSONReplaces.Count; i++)
        {
          ReplaceNode rn = JSONReplaces[i];
          char intermediate = (char) ('\u7000' + i);
          temp = StaticReplace(temp, rn.LookFor, intermediate.ToString(), SCO);
        }
        for (int i = 0; i < JSONReplaces.Count; i++)
        {
          ReplaceNode rn = JSONReplaces[i];
          char intermediate = (char) ('\u7000' + i);
          temp = StaticReplace(temp, intermediate.ToString(), rn.ReplaceWith ?? SE, SCO);
        }
        return temp;
      }
    }

    public string ReplaceIfContainsGroup (Match match, string group, string replaceWith) =>
      match?.Groups.ContainsKey(group) == true ? text.Replace(match, replaceWith) : text;
    public string ReplaceAllIfContainsGroup (MatchCollection matches, string group, string replaceWith)
    {
      if (matches is null)
        return text;
      foreach (Match m in matches)
        text = text.ReplaceIfContainsGroup(m, group, replaceWith);
      return text;
    }
    public bool Equals (char c) => text?.Length == 1 && c == text[0];
    public bool EqualsAny (StringComparison sc = SCO, params IEnumerable<string> list) =>
      list.Any(s2 => text.Equals(s2, sc));
    public bool EqualsAll (StringComparison sc = SCO, params IEnumerable<string> list) =>
      list.All(s2 => text.Equals(s2, sc));
    public bool StartsWithAny (StringComparison sc = SCO, params IEnumerable<string> list) =>
      list.Any(s2 => text.StartsWith(s2, sc));
    public bool EndsWithAny (StringComparison sc = SCO, params IEnumerable<string> list) =>
      list.Any(s2 => text.EndsWith(s2, sc));
    public bool ContainsAny (StringComparison sc = SCO, params IEnumerable<string> list) =>
      list.Any(s2 => text.Contains(s2, sc));
    public bool ContainsNewLine () => text?.ContainsAny(SCO, Chars.NewLines) == true;
  }
  /// <summary>String Extensions</summary>
  /// <param name="text">The string to check.</param>
  extension(string text)
  {
    /// <summary>Checks if this string is a positive integer.</summary>
    /// <returns><see langword="true"/> if the <see langword="string"/> is a positive integer, <see langword="false"/> otherwise.</returns>
    public bool IsPosInteger => int.TryParse(text, out int i) && i >= 0;
    public bool IsNamedGroup => !text.IsPosInteger;

    public string ReplaceRange (int start, int length, char rep = '\0')
    {
      if (text is null)
        return SE;

      char[] array = text.ToCharArray();

      if (start + length > array.Length)
        throw new ArgumentOutOfRangeException(nameof(start));

      for (int i = start; i < length; i++)
        array[i] = rep;

      return new(array);
    }
    public string this[Range pos] => text[pos.Start..pos.End];
    public string PreReplace (int changed_pos) => text[..(changed_pos - 1)];
    public string PostReplace (int changed_pos, int replace_length) => text[(changed_pos + replace_length)..];
    public string RecursiveReplace (string lf, string rw, StringComparison options = SCO)
    {
      string temp = text;

      while (temp.Contains(lf, options))
        temp = temp.Replace(lf, rw, options);

      return temp;
    }
    public string StaticReplace (string lf, string rw, StringComparison options = SCO)
    {
      string temp = text.RecursiveReplace(lf, "\u7000", options);
      return temp.RecursiveReplace("\u7000", rw, options);
    }
    public (int Line, int Col) Get2DPosition (int position)
    {
      if (text is null || position < 0)
        return (DNE, DNE);
      string before = text[..position];

      int lnst = before.LastIndexOfAny(Chars.NewLines, text.Length - 1, SCO, out _);
      int lines = before.ContainsCount(Chars.NewLines, SCO);
      int col = before.Length - lnst;
      return (lines, col);
    }
    public int Get1DPosition (int line, int col)
    {
      if (string.IsNullOrEmpty(text) || line < 0 || col < 0)
        return DNE;
      string[] lines = text.Split('\n');
      string[] beforelns = lines[0..line];
      string flat = beforelns.TextJoin("\n");
      return flat.Length + col;
    }
  }
  /// <summary>string extensions</summary>
  /// <param name="text">The <see langword="string"/> to check.</param>
  extension([MaybeNullWhen(true), NotNullWhen(false)] string? text)
  {
    /// <summary>Checks if a <see langword="string"/> is <see langword="null"/> or empty.</summary>
    /// <returns><see langword="true"/> if the <see langword="string"/> is empty or is <see langword="null"/>, <see langword="false"/> otherwise.</returns>
    public bool IsEmpty => string.IsNullOrEmpty(text);
  }
  /// <summary>string extensions</summary>
  /// <param name="text">The <see langword="string"/> to check.</param>
  extension([NotNullWhen(true), MaybeNullWhen(false)] string? text)
  {
    /// <summary>Checks if a <see langword="string"/> is not <see langword="null"/> or empty.</summary>
    /// <returns><see langword="false"/> if the <see langword="string"/> is empty or <see langword="null"/>, <see langword="true"/> otherwise.</returns>
    public bool IsNotEmpty => !text.IsEmpty;

    /// <summary>Shorthand for case insensitive ordinal comparison.</summary>
    /// <param name="other">The other text.</param>
    /// <returns><see langword="true"/> if the values match, otherwise <see langword="false"/>.</returns>
    /// <remarks>If either <paramref name="other"/> or <paramref name="text"/> are <see langword="null"/>, this method will return <see langword="false"/>.</remarks>
    public bool Like ([NotNullWhen(true)] string? other) => text?.Equals(other, SCOIC) ?? false;
    /// <summary>Shorthand for case insensitive ordinal comparison.</summary>
    /// <param name="other">The other text.</param>
    /// <returns><see langword="true"/> if any of the values match, otherwise <see langword="false"/>.</returns>
    /// <remarks>If either <paramref name="other"/> is empty, or <paramref name="text"/> is <see langword="null"/>, this method will return <see langword="false"/>.</remarks>
    public bool Like (params IEnumerable<string> other) => !text.IsEmpty && (text?.Any(Like, other) ?? false);
    public bool Any (Func<string, string?, bool> func, params IEnumerable<string>? other) => other?.Any(item => func(item, text)) ?? false;
  }
  /// <summary>string extensions</summary>
  /// <param name="lines">The <see langword="string"/>[] to check.</param>
  extension(IEnumerable<string> lines)
  {
    public int Get1DPosition (int line, int col, string newline_characters = "\n")
    {
      if (lines?.Any() != true || line < 0 || col < 0)
        return DNE;
      string[] beforelns = lines[0..line];
      string flat = beforelns.TextJoin(newline_characters);
      return flat.Length + col;
    }
  }

  extension([NotNull] string? text)
  {
    public void ThrowIfNullOrEmpty ()
    {
      if (text.IsEmpty)
        throw new ANEx(nameof(text));
    }
    public string this[Pos pos] => text is not null && text.Length > pos.End && pos.Start >= 0 ? text[pos.Start..(pos.End + 1)] : text = SE;
  }

  extension(string data)
  {
    public T ToEnum<T> () where T : struct => Enum.Parse<T>(data);
    public int ToInt (Type type) => (int) Enum.Parse(type, data);
  }

  extension([SS("regex")] string rx)
  {
    public bool TryMatchAt (RegexOptions options, int index, string input, [NotNullWhen(true)] out MatchDataSet? match)
    {
      match = null;
      Match attempt = Regex.Match(input, rx, options);

      if (attempt.Success && attempt.Index == index)
      {
        match = attempt.ToMatchData();
        return true;
      }

      return false;
    }
  }
}
