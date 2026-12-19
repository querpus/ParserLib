using System.IO;

using Common.Extensions;

using Parser;

using static Common.Names;

namespace ParserInterface;

public partial class RunnerForm : Form
{
  [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
  public Spec CurrentSpec { get; set; }
  [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
  public XParser Parser { get; set; }

  private string _file_text = SE;
  private bool _first_op = true;
  private Memory<byte> _file_bytes = Memory<byte>.Empty;

  private void AssignInput ()
  {
    if (CurrentSpec.IsTextFile)
    {
      _file_text = File.ReadAllText(InputFilePathCombo.Text);
    }
    else
    {
      _file_bytes = File.ReadAllBytes(InputFilePathCombo.Text);
    }
  }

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
    Common.Debug.SetStreamOut(new RichTextBoxWriter(ConsoleBox));
    Parser.ParserAdvanced += TreeViewUpdate;
    Parser.ParsedOperations.Foreach(o => _ = OpTreeView.Nodes.Add(o.GetTreeNode()));
  }

  private void AdvanceButton_Click (object sender, EventArgs e)
  {
    if (Parser.NextOpIndex == DNE)
    {
      AcceptButton = ResetButton;
      ResetButton.Enabled = true;
    }

    if (Parser.OpIndex == 0 && _first_op)
    {
      LastStatusBox.Text = Parser.ParseOneStep().ToString();
      CurrentOpBox.Text = Parser.ParsedOperations[Parser.OpIndex].TypeName;
      _first_op = false;
    }
    else
    {
      Parser.AdvanceOpIndex();
      CurrentOpBox.Text = Parser.ParsedOperations[Parser.OpIndex].TypeName;
      LastStatusBox.Text = Parser.ParseOneStep().ToString();
    }
  }

  private void InitializeButton_Click (object sender, EventArgs e)
  {
    try
    {
      AssignInput();
    }
    catch
    {
      _ = MessageBox.Show("Invalid path. Could not load file.");
      return;
    }

    if (CurrentSpec.IsTextFile)
    {
      Parser.SetInput(_file_text);
    }
    else
    {
      Parser.SetInput(_file_bytes);
    }

    CurrentOpBox.Text = Parser.ParsedOperations[0].TypeName;

    AdvanceButton.Enabled = true;
    InitializeButton.Enabled = false;
    AcceptButton = AdvanceButton;
  }

  private void TreeViewUpdate (object? sender, ParserEventArgs e)
  {
    OpTreeView.Nodes[e.OpIndex].BackColor = Color.Aqua;
    OpTreeView.Nodes[e.OpIndex].ImageKey = "StatusOk";
    OpTreeView.Nodes[e.NextOpIndex].BackColor = Color.Green;
    Application.DoEvents();
  }

  private void LastStatusBox_TextChanged (object sender, EventArgs e) =>
    LastStatusBox.BackColor = LastStatusBox.Text switch
    {
      "Pass" => Color.Green,
      "Skipped" => Color.YellowGreen,
      "EndCommand" => Color.DarkGray,
      string when LastStatusBox.Text.Contains("Fail") => Color.Red,
      _ => Color.LightGray
    };

  private void CloseButton_Click (object sender, EventArgs e) => Common.Debug.ResetStreamOut();

  private void BrowseButton_Click (object sender, EventArgs e)
  {
    var result = OpenInputFileDialog.ShowDialog();

    if (result == DialogResult.OK)
    {
      InputFilePathCombo.Text = OpenInputFileDialog.FileName;
    }
  }
}
