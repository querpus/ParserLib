using Common.Extensions;

using Parser;
using Parser.Condition;
using Parser.Ops;
using Parser.Ops.Text;

namespace ParserInterface;

public partial class OperationForm : Form
{
  private Spec? LoadedSpec { get; set; }
  public OperationForm () => InitializeComponent();
  private void ChooseSpecButton_Click (object sender, EventArgs e)
  {
    ChooseSpec chooseSpec = new();
    DialogResult result = chooseSpec.ShowDialog();

    if (result == DialogResult.OK && chooseSpec.SelectedSpec is not null)
    {
      LoadedSpec = chooseSpec.SelectedSpec;
      SpecNameBox.Text = LoadedSpec.Name;
      StrategyNameBox.Items.Clear();
      int pos = StrategyNameBox.Items.Add("default");
      StrategyNameBox.SelectedIndex = pos;
      StrategyNameBox.Refresh();
      ReloadButton.Enabled = true;
    }
    else if (LoadedSpec is null)
    {
      ReloadButton.Enabled = false;
      StrategyNameBox.Items.Clear();
    }
  }

  private void OperationTreeView_AfterSelect (object sender, TreeViewEventArgs e)
  {
    if (e.Node is null)
      return;

    void hideAllParams ()
    {
      OpParamLabel1.Visible = false;
      OpParamBox1.Visible = false;
      OpParamLabel2.Visible = false;
      OpParamBox2.Visible = false;
      OpParamLabel3.Visible = false;
      OpParamBox3.Visible = false;
    }
    TextBox getParamBox (int index) => index switch
    {
      1 => OpParamBox1,
      2 => OpParamBox2,
      3 => OpParamBox3,
      4 => OpParamBox4,
      5 => OpParamBox5,
      _ => throw new ArgumentOutOfRangeException(nameof(index), "Index must be between 1 and 3.")
    };
    Label getParamLabel (int index) => index switch
    {
      1 => OpParamLabel1,
      2 => OpParamLabel2,
      3 => OpParamLabel3,
      4 => OpParamLabel4,
      5 => OpParamLabel5,
      _ => throw new ArgumentOutOfRangeException(nameof(index), "Index must be between 1 and 3.")
    };
    void writeParam<T> (int index, string label, T? value, bool grey_if_null_or_default = false)
    {
      var box = getParamBox(index);
      var lbl = getParamLabel(index);

      lbl.Text = label;
      box.Text = value switch
      {
        string s => s,
        int i => $"{i}",
        decimal d => $"{d}",
        object o => $"{o}",
        null => "<null>"
      };
      lbl.Visible = true;
      box.Visible = true;

      if ((value?.Equals(default(T)) ?? true) && grey_if_null_or_default)
      {
        box.BackColor = Color.DimGray;
      }
      else
      {
        box.BackColor = Color.GhostWhite;
      }
    }

    hideAllParams();

    switch (e.Node.Tag)
    {
      case TokenizeOperation tokop:
        OpTypeBox.Text = "Tokenize";
        writeParam(1, "Input Key", tokop.InputKey);
        writeParam(2, "Output Key", tokop.OutputKey);
        writeParam(3, "Tokenizer Type", tokop.Tokenizer);
        break;
      case SplitOperation spop:
        OpTypeBox.Text = "Split";
        writeParam(1, "Input Key", spop.InputKey);
        writeParam(2, "Output Key", spop.OutputKey);
        writeParam(3, "Split Type", spop.Procedure);
        break;
      case ReadDataOperation rddtop:
        OpTypeBox.Text = "ReadData";
        writeParam(1, "Content Key", rddtop.ContentKey);
        writeParam(2, "Output Key", rddtop.OutputKey);
        writeParam(3, "Read Mode", rddtop.Mode);
        writeParam(4, "Length", rddtop.Length);
        break;
      case IfBlockConditional option:
        OpTypeBox.Text = "IfBlock";
        writeParam(1, "Condition", option.Condition);
        break;
      case ForCountOperation fcop:
        writeParam(1, "Cursor Key", fcop.CursorKey);
        writeParam(2, "Length Key", fcop.LengthKey);
        writeParam(3, "Length", fcop.Length);
        OpTypeBox.Text = "ForCountOperation";
        break;
      case IOperation operation:
        OpTypeBox.Text = operation.TypeName;
        break;
      default:
        OpTypeBox.Text = "";
        break;
    }
  }

  private static TreeNode GetTreeNode (IOperation operation)
  {
    TreeNode node = new(operation.TypeName) { Tag = operation };

    if (operation is IfOperation ifOp)
    {
      node.Name = "If Block";
      foreach (IfBlockConditional option in ifOp.Options)
      {
        string name = option.Condition is null ? "Else" : "If (" + option.Condition + ")";

        TreeNode ifnode = new(name) { Tag = option };

        option.Operations.Foreach(o => _ = ifnode.Nodes.Add(GetTreeNode(o)));

        _ = node.Nodes.Add(ifnode);
      }
    }
    else if (operation is LoopOperation loopOp)
    {
      loopOp.Operations.Foreach(o => _ = node.Nodes.Add(GetTreeNode(o)));
    }
    return node;
  }

  private void ReloadButton_Click (object sender, EventArgs e)
  {
    OperationTreeView.Nodes.Clear();
    if (ParseOperationsCheck.Checked && LoadedSpec is not null)
    {
      XParser parser = new(LoadedSpec);
      parser.ParsedOperations.Foreach(o => _ = OperationTreeView.Nodes.Add(GetTreeNode(o)));
    }
    else
    {
      LoadedSpec?.Operations.Foreach(o => _ = OperationTreeView.Nodes.Add(GetTreeNode(o)));
    }
  }

  private void EditButton_Click (object sender, EventArgs e)
  {
    //TODO: Edit Operations
  }

  private void ExecuteButton_Click (object sender, EventArgs e)
  {
    if (LoadedSpec is null)
      return;

    RunnerForm runner = new(LoadedSpec);

    runner.Show();
  }
}
