using System.Runtime.CompilerServices;

using static Common.Chars;
using static Common.MsgClass;

using M = Common.MsgClass;

namespace Common;

/// <summary>Static class containing debugging log functions and other useful tools.</summary>
public static class Debug
{
  #region Private Properties and Methods
  private static readonly TextWriter OriginalConsoleOut = Console.Out;
  private static void DoLog (string? msg, ConsoleColor? back = null, ConsoleColor? text = null, bool partial = false)
  {
    try
    {
      msg ??= "␀";
      if (back is not null) Console.BackgroundColor = back.Value;
      if (text is not null) Console.ForegroundColor = text.Value;
      if (partial)
        Console.Write(msg);
      else
        Console.WriteLine(msg);
      if (back is not null || text is not null) Console.ResetColor();
    }
    catch (Exception)
    {
      throw;
    }
  }
  private static void DoLogHead (M cls, string classname, [CallerMemberName] string method = "")
  {
    string format = $"{classname}.{method} : ";

    if (method.StartsWithAny(SCO, "[", "("))
      format = $"{classname}{method} : ";

    DoLog(format, GetBackColor(cls), GetTextColor(cls), true);
  }
  private static void DoLogHead (M cls, string caller) =>
    DoLog($"{caller} : ", GetBackColor(cls), GetTextColor(cls), true);
  private static ConsoleColor GetTextColor (M msg) => msg switch
  {
    M.Debug or BlueInfo => C_Blue,
    Forced or BlueValue => C_Cyan,
    Hidden => C_Black,
    Warning => C_Yellow,
    GreenInfo => C_Green,
    Prompt => ConsoleColor.DarkMagenta,
    Critical => C_Red,
    Error => C_DarkRed,
    _ => C_White
  };
  /// <summary>Gets the background color.</summary>
  /// <param name="msg">The message class.</param>
  /// <returns>Always returns black.</returns>
  private static ConsoleColor GetBackColor (M msg) => msg switch
  {
    _ => C_Black,
  };
  #endregion
  /// <summary>Set to define what level of debugging information to display.</summary>
  public static LogClass Verbosity { get; set; }

  /// <summary>Sets the output stream.</summary>
  /// <param name="stream">The stream to output to.</param>
  public static void SetStreamOut (TextWriter stream) => Console.SetOut(stream);
  public static void ResetStreamOut () => Console.SetOut(OriginalConsoleOut);
  /// <summary>Clears the console.</summary>
  public static void ClearLog () => Console.Clear();
  /// <summary>Only writes the location of the log, and does not add a newline.</summary>
  /// <param name="cls">The color if not default.</param>
  /// <param name="obj">The calling object.</param>
  /// <param name="method">The method name.</param>
  public static void LogHead (M cls = M.Debug, object? obj = null, [CallerMemberName] string method = "") => DoLogHead(cls, obj.TypeName, method);
  /// <summary>Logs a portion of a line to the output stream, and does not append a line feed.</summary>
  /// <param name="cls">The message class of this part.</param>
  /// <param name="part">The text content.</param>
  public static void LogPart (M cls, string? part) =>
    DoLog(part, GetBackColor(cls), GetTextColor(cls), true);
  public static void LogPart (M cls, int part) =>
    DoLog($"{part}", GetBackColor(cls), GetTextColor(cls), true);
  /// <summary>Writes a newline to the output stream.</summary>
  /// <param name="back">The background color.<br/>Default is black.</param>
  public static void NewLine (ConsoleColor back = C_Black) => DoLog(LFs, back, back, true);
  /// <summary>Logs a message to the output stream using the callers name.</summary>
  /// <param name="msgClass">The color and verbosity of the message.</param>
  /// <param name="message">The message text.</param>
  /// <param name="caller">The name of the caller of this method.</param>
  /// <param name="method">The name of this method.</param>
  public static void Log (M msgClass, string? message, string caller, [CallerMemberName] string method = "")
  {
    if (method.IsEmpty)
      DoLogHead(M.Debug, caller);
    else
      DoLogHead(M.Debug, caller, method);
    LogPart(msgClass, message);
    NewLine();
  }
  /// <summary>Logs a message to the output stream.</summary>
  /// <param name="msgClass">The color and verbosity of the message.</param>
  /// <param name="message">The message text.</param>
  /// <param name="caller">The object calling this method.</param>
  /// <param name="method">The name of this method.</param>
  public static void Log (M msgClass, string? message, object caller, [CallerMemberName] string method = "") => Log(msgClass, message, caller.TypeName, method);
}
