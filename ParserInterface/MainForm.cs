using Common.Extensions;

using Parser;
using Parser.Condition;
using Parser.Ops;

namespace ParserInterface;

public partial class MainForm : Form
{
  private Spec? LoadedSpec { get; set; }
  public MainForm () => InitializeComponent();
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
  }

  private void OperationTreeView_AfterSelect (object sender, TreeViewEventArgs e)
  {
    //TODO: Finish this.
  }

  private TreeNode GetTreeNode (IOperation operation)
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
}
