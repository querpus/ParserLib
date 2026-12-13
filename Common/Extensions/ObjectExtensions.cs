//#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
#pragma warning disable RCS1263 // extension parameters

namespace Common.Extensions;

public static class ObjectExtensions
{
  private const string NullString = "<null>";

  extension([NotNull] object? obj)
  {
    public void ThrowIfNull (string? msg = null)
    {
      if (msg is not null && obj is null)
      {
        throw new ANEx(nameof(msg), msg);
      }
      else if (obj is null)
      {
        throw new ANEx(nameof(msg), "No Message Defined");
      }
    }
  }
  /// <summary>Extensions for <see cref="object"/>.</summary>
  /// <param name="obj">The object reference.</param>
  extension(object? obj)
  {
    public string TypeName => obj?.GetType().Name ?? NullString;
    /// <summary>Returns the object as a collection.</summary>
    /// <returns>A collection from the object given, or an empty collection if the object cannot be translated.</returns>
    public Collection<object> AsCollection () => obj.AsCollection<object>();
    /// <summary>Returns the object as a collection.</summary>
    /// <typeparam name="T">The type of collection expected.</typeparam>
    /// <returns>A collection from the object given, or an empty collection if the object cannot be translated.</returns>
    public Collection<T> AsCollection<T> ()
    {
      if (obj is not IEnumerable enumerable)
        return [];

      IEnumerable<T> result = enumerable.OfType<T>();
      return [.. result];
    }
    public string ToString (bool strip_special_chars, bool replace_line_endings = false) =>
      strip_special_chars ? obj?.ToString()?.FormatControlChars(replace_line_endings) ?? NullString : obj?.ToString() ?? NullString;
    public string ToString (int indent) => obj?.ToString() ?? SE;
    public string DecodeAsEnum (Type enumType)
    {
      ANEx.ThrowIfNull(enumType);
      ANEx.ThrowIfNull(obj);
      return !enumType.IsEnum
        ? throw new ArgumentException("Type must be an enum.", nameof(enumType))
        : Enum.GetName(enumType, obj) ?? obj.ToString()!;
    }
  }
  extension(object)
  {
    /// <summary>Throws an <see cref="InvalidOperationException"/> if <paramref name="condition"/> is <see langword="false"/>.</summary>
    /// <param name="condition">The condition to evaluate.</param>
    /// <param name="msg">The message of the exception.</param>
    /// <param name="iftrue">The value to return if true.</param>
    /// <returns>Returns <paramref name="iftrue"/> if <paramref name="condition"/> is <see langword="true"/>, otherwise does not return.</returns>
    /// <exception cref="InvalidOperationException">Thrown if <paramref name="condition"/> is <see langword="false"/>.</exception>
    public static dynamic? ThrowIfFalse ([DoesNotReturnIf(false)] bool condition, string? msg = null, dynamic? iftrue = default)
    {
      if (condition)
        return iftrue;

      if (msg is not null)
        throw new InvalidOperationException(msg);
      throw new InvalidOperationException();
    }
    [DoesNotReturn]
    public static dynamic NotSupported (string? msg = null)
    {
      if (msg is not null)
        throw new NotSupportedException(msg);
      throw new NotSupportedException();
    }
    /// <summary>Does Nothing.</summary>
    public static void DoNothing () { }
  }
  extension(StreamReader? reader)
  {
    /// <summary>Resets the <see cref="StreamReader"/> to the beginning of the stream.</summary>
    public void Reset () => reader?.BaseStream.Position = 0;
  }
  extension<T> (Stack<T> stack)
  {
    public bool IsNotEmpty => !stack.IsEmpty;
    public string GetHierarchy (Func<T, string> string_method, string delim)
    {
      if (stack.IsEmpty)
        return "<Empty Stack>";

      string result = "";

      foreach (var item in stack)
      {
        if (result.IsEmpty)
          result = string_method(item);
        else
          result += delim + string_method(item);
      }

      return result;
    }
  }
  extension(NumberStyles styles)
  {
    /// <summary>Determines if a <see cref="NumberStyles"/> object contains the binary flag.</summary>
    /// <returns><see langword="true"/> if <paramref name="styles"/> contains <see cref="NumberStyles.AllowBinarySpecifier"/>, otherwise <see langword="false"/>.</returns>
    public bool IsBinary () => styles.HasFlag(NumberStyles.AllowBinarySpecifier);
  }

  extension(bool b)
  {
    public static bool TryParseLoose (string input, [NotNullWhen(true)] out bool? result)
    {
      if (input.Like("true", "yes", "1", "on", "enabled"))
      {
        result = true;
        return true;
      }
      else if (input.Like("false", "no", "0", "off", "disabled"))
      {
        result = false;
        return true;
      }
      else
      {
        result = null;
        return false;
      }
    }
  }
}
