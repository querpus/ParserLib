using System.IO;
using System.Text;

namespace ParserInterface;

public class RichTextBoxWriter (RichTextBox box) : TextWriter
{
  public override void Write (char value) => AttemptToWrite(value.ToString());
  public override void Write (string? value) => AttemptToWrite(value);
  public override void WriteLine (string? value) => AttemptToWrite(value + '\n');

  private void AttemptToWrite (string? value)
  {
    if (box.IsDisposed)
    {
      Common.Debug.ResetStreamOut();
      return;
    }
    box.AppendText(value);
  }

  public override Encoding Encoding => Encoding.UTF8;
}
