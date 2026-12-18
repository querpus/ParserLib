using Parser;

namespace ParserInterface;

public partial class RunnerForm : Form
{
  [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
  public Spec CurrentSpec { get; set; }
  [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
  public XParser Parser { get; set; }

  public RunnerForm (Spec spec)
  {
    InitializeComponent();
    CurrentSpec = spec;
    Parser = new(spec);
  }

  private void RunnerForm_Load (object sender, EventArgs e)
  {
    SpecBox.Text = CurrentSpec.Name;
    StrategyBox.Text = "default";
    Common.Debug.SetStream(new RichTextBoxWriter(richTextBox1));
  }

  private void AdvanceButton_Click (object sender, EventArgs e)
  {
    //TODO: advance parser
  }
}
