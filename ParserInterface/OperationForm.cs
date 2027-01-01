using System.IO;

using Common.Extensions;

using Parser;
using Parser.Condition;
using Parser.Ops;
using Parser.Ops.Text;
using Parser.Specification;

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
      StrategyNameBox.SelectedIndex = StrategyNameBox.Items.Add("default");
      StrategyNameBox.Refresh();
      ReloadButton.Enabled = true;
      EditButton.Enabled = true;
      ExecuteButton.Enabled = true;
    }
    else if (LoadedSpec is null)
    {
      SpecNameBox.Text = "";
      EditButton.Enabled = false;
      ExecuteButton.Enabled = false;
      ReloadButton.Enabled = false;
      StrategyNameBox.Items.Clear();
    }
  }

  private void OperationTreeView_AfterSelect (object sender, TreeViewEventArgs e)
  {
    if (e.Node is null)
      return;

    if (e.Node.Tag is IOperation o)
    {
      ContinueCheck.CheckState = o.ContinueOnFail ? CheckState.Checked : CheckState.Unchecked;
      SkipCheck.CheckState = o.SkipOperation ? CheckState.Checked : CheckState.Unchecked;
    }
    else
    {
      ContinueCheck.CheckState = CheckState.Indeterminate;
      SkipCheck.CheckState = CheckState.Indeterminate;
    }

    void hideAllParams ()
    {
      for (int i = 1; i <= 6; i++)
      {
        getParamBox(i).Visible = false;
        getParamLabel(i).Visible = false;
      }
    }
    TextBox getParamBox (int index) => index switch
    {
      1 => OpParamBox1,
      2 => OpParamBox2,
      3 => OpParamBox3,
      4 => OpParamBox4,
      5 => OpParamBox5,
      6 => OpParamBox6,
      _ => throw new ArgumentOutOfRangeException(nameof(index), "Index must be between 1 and 6.")
    };
    Label getParamLabel (int index) => index switch
    {
      1 => OpParamLabel1,
      2 => OpParamLabel2,
      3 => OpParamLabel3,
      4 => OpParamLabel4,
      5 => OpParamLabel5,
      6 => OpParamLabel6,
      _ => throw new ArgumentOutOfRangeException(nameof(index), "Index must be between 1 and 6.")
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
      case DebugToStringOperation dtsop:
        OpTypeBox.Text = "DebugToString";
        writeParam(1, "Input Key", dtsop.InputKey);
        break;
      case LabelOperation lop:
        OpTypeBox.Text = "Label";
        writeParam(1, "Name", lop.Name);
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
        writeParam(4, "Length", rddtop.Length, true);
        writeParam(5, "Length Key", rddtop.LengthKey, true);
        writeParam(6, "Encoding", rddtop.Encoding);
        break;
      case InitializeOperation iop:
        OpTypeBox.Text = "Initialize";
        writeParam(1, "Initial Key", iop.InitialKey);
        writeParam(2, "Collection Type", iop.Type);
        writeParam(3, "Value Type", iop.ValueType);
        writeParam(4, "Key Type", iop.KeyType, true);
        break;
      case IfBlockConditional option:
        OpTypeBox.Text = "IfBlock";
        writeParam(1, "Condition", option.Condition);
        break;
      case ForCountOperation fcop:
        writeParam(1, "Cursor Key", fcop.CursorKey);
        writeParam(2, "Length Key", fcop.LengthKey, true);
        writeParam(3, "Length", fcop.Length, true);
        OpTypeBox.Text = "ForCount";
        break;
      case IOperation operation:
        OpTypeBox.Text = operation.TypeName;
        Library libref = Library.InitializeLibrary();
        var attributes = libref.LookupOperation(operation)?.Attributes.Where(kvp => !kvp.Key.Like("skip", "continue_on_fail"));

        if (attributes != null)
        {
          for (int i = 1; i <= 6 && i <= attributes.ICount; i++)
          {
            writeParam(i, attributes[i - 1].Key, attributes[i - 1].Value.PropertyInfo.GetValue(operation));
          }
        }

        break;
      default:
        OpTypeBox.Text = "";
        break;
    }

    XMLOpBox.Text = OperationSerializer.Serialize(e.Node.Tag as IOperation);
  }

  private void ReloadButton_Click (object sender, EventArgs e)
  {
    OperationTreeView.Nodes.Clear();
    if (ParseOperationsCheck.Checked && LoadedSpec is not null)
    {
      XParser parser = new(LoadedSpec);
      parser.ParsedOperations.Foreach(o => _ = OperationTreeView.Nodes.Add(o.GetTreeNode()));
    }
    else
    {
      LoadedSpec?.Operations.Foreach(o => _ = OperationTreeView.Nodes.Add(o.GetTreeNode()));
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

  private void ExportButton_Click (object sender, EventArgs e)
  {
    using SaveFileDialog saveFileDialog = new()
    {
      AddExtension = true,
      ShowHiddenFiles = false,
      CheckFileExists = false,
      DefaultExt = "xml",
      Title = "Export Operation XML",
      AddToRecent = true,
    };

    DialogResult result = saveFileDialog.ShowDialog();

    string data = OperationSerializer.SerializeStrategy(LoadedSpec?.Operations);

    if (DialogResult == DialogResult.OK)
    {
      File.WriteAllText(saveFileDialog.FileName, data);
    }
  }
}
