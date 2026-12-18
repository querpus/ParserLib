using System.IO;
using System.Text;

namespace ParserInterface;

public class RichTextBoxWriter (RichTextBox box) : TextWriter
{
  public override void Write (char value) => box.AppendText(value.ToString());
  public override void WriteLine (string? value) => box.AppendText(value + '\n');

  public override Encoding Encoding => Encoding.Unicode;
}
