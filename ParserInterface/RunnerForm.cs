using System.IO;

using Common.Extensions;

using Parser;
using Parser.Specification;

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
    Parser.OperationPerformed += TreeViewUpdate;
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
      Parser.AdvanceOperation();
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
    ResetButton.Enabled = true;

    OpTreeView.Nodes[0].BackColor = Color.Yellow;
  }

  private void SetNodeStatus (int index, OpStatus status, Color backcolor)
  {
    if (index == DNE)
      return;

    OpTreeView.Nodes[index].BackColor = backcolor;
    OpTreeView.Nodes[index].StateImageKey = status switch
    {
      _ when index == Parser.NextOpIndex => "Next",
      OpStatus.AtStart => "Unknown",
      OpStatus.Error => "Error",
      OpStatus.Skipped => "Info",
      _ when status.IsEnd => "End",
      _ when status.IsFail => "Error",
      _ => "Pass",
    };
  }

  private void TreeViewUpdate (object? sender, ParserEventArgs e)
  {
    SetNodeStatus(e.OpIndex, e.LastStatus, Color.Green);

    if (e.NextOpIndex == DNE)
      SetNodeStatus(e.OpIndex, e.LastStatus, Color.Red);
    else
      SetNodeStatus(e.NextOpIndex, OpStatus.AtStart, Color.Yellow);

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

  private void CloseButton_Click (object sender, EventArgs e)
  {
    Common.Debug.ResetStreamOut();
    Close();
  }

  private void BrowseButton_Click (object sender, EventArgs e)
  {
    var result = OpenInputFileDialog.ShowDialog();

    if (result == DialogResult.OK)
    {
      InputFilePathCombo.Text = OpenInputFileDialog.FileName;
    }
  }

  private void ResetButton_Click (object sender, EventArgs e)
  {
    OpTreeView.Nodes.Foreach(node =>
    {
      TreeNode tn = (node as TreeNode)!;
      tn.StateImageKey = "";
      tn.BackColor = Color.White;
    });
    Parser = new XParser(CurrentSpec);
    AdvanceButton.Enabled = false;
    ResetButton.Enabled = false;
    InitializeButton.Enabled = true;
    AcceptButton = InitializeButton;
    LastStatusBox.Text = "";
    LastStatusBox.BackColor = Color.LightGray;
  }
}
