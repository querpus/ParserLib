using System.Drawing;

namespace ParserInterface;

partial class OperationForm
{
  /// <summary>
  ///  Required designer variable.
  /// </summary>
  private IContainer components = null;

  /// <summary>
  ///  Clean up any resources being used.
  /// </summary>
  /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
  protected override void Dispose (bool disposing)
  {
    if (disposing && (components != null))
    {
      components.Dispose();
    }
    base.Dispose(disposing);
  }

  #region Windows Form Designer generated code

  /// <summary>
  ///  Required method for Designer support - do not modify
  ///  the contents of this method with the code editor.
  /// </summary>
  private void InitializeComponent ()
  {
    components = new Container();
    OperationTreeView = new TreeView();
    ReloadButton = new Button();
    label1 = new Label();
    OpDataBox = new GroupBox();
    SkipCheck = new CheckBox();
    ContinueCheck = new CheckBox();
    label6 = new Label();
    XMLOpBox = new TextBox();
    groupBox1 = new GroupBox();
    OpParamLabel1 = new Label();
    OpParamBox5 = new TextBox();
    OpParamBox4 = new TextBox();
    OpParamBox3 = new TextBox();
    OpParamBox1 = new TextBox();
    OpParamBox2 = new TextBox();
    OpParamLabel5 = new Label();
    OpParamLabel4 = new Label();
    OpParamLabel2 = new Label();
    OpParamLabel3 = new Label();
    OpTypeBox = new TextBox();
    label3 = new Label();
    SpecDataBox = new GroupBox();
    SpecTypeBox = new TextBox();
    label5 = new Label();
    SpecNameBox = new TextBox();
    label4 = new Label();
    EditButton = new Button();
    ExecuteButton = new Button();
    ChooseSpecButton = new Button();
    StrategyNameBox = new ComboBox();
    label2 = new Label();
    ParseOperationsCheck = new CheckBox();
    OperationContextMenuStrip = new ContextMenuStrip(components);
    EditMenuItemContextMenuStrip = new ToolStripMenuItem();
    OpParamLabel6 = new Label();
    OpParamBox6 = new TextBox();
    ExportButton = new Button();
    OpDataBox.SuspendLayout();
    groupBox1.SuspendLayout();
    SpecDataBox.SuspendLayout();
    OperationContextMenuStrip.SuspendLayout();
    SuspendLayout();
    // 
    // OperationTreeView
    // 
    OperationTreeView.Anchor =  AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
    OperationTreeView.ContextMenuStrip = OperationContextMenuStrip;
    OperationTreeView.Location = new Point(12, 103);
    OperationTreeView.Name = "OperationTreeView";
    OperationTreeView.Size = new Size(184, 304);
    OperationTreeView.TabIndex = 0;
    OperationTreeView.AfterSelect += OperationTreeView_AfterSelect;
    // 
    // ReloadButton
    // 
    ReloadButton.Location = new Point(121, 74);
    ReloadButton.Name = "ReloadButton";
    ReloadButton.Size = new Size(75, 23);
    ReloadButton.TabIndex = 1;
    ReloadButton.Text = "Reload";
    ReloadButton.UseVisualStyleBackColor = true;
    ReloadButton.Click += ReloadButton_Click;
    // 
    // label1
    // 
    label1.AutoSize = true;
    label1.Location = new Point(12, 78);
    label1.Name = "label1";
    label1.Size = new Size(86, 15);
    label1.TabIndex = 2;
    label1.Text = "Operations List";
    // 
    // OpDataBox
    // 
    OpDataBox.Anchor =  AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
    OpDataBox.Controls.Add(SkipCheck);
    OpDataBox.Controls.Add(ContinueCheck);
    OpDataBox.Controls.Add(label6);
    OpDataBox.Controls.Add(XMLOpBox);
    OpDataBox.Controls.Add(groupBox1);
    OpDataBox.Controls.Add(OpTypeBox);
    OpDataBox.Controls.Add(label3);
    OpDataBox.Location = new Point(202, 98);
    OpDataBox.Name = "OpDataBox";
    OpDataBox.Size = new Size(586, 340);
    OpDataBox.TabIndex = 4;
    OpDataBox.TabStop = false;
    OpDataBox.Text = "Operation Data";
    // 
    // SkipCheck
    // 
    SkipCheck.AutoSize = true;
    SkipCheck.Enabled = false;
    SkipCheck.Location = new Point(6, 129);
    SkipCheck.Name = "SkipCheck";
    SkipCheck.Size = new Size(104, 19);
    SkipCheck.TabIndex = 7;
    SkipCheck.Text = "Skip Operation";
    SkipCheck.UseVisualStyleBackColor = true;
    // 
    // ContinueCheck
    // 
    ContinueCheck.AutoSize = true;
    ContinueCheck.Enabled = false;
    ContinueCheck.Location = new Point(6, 104);
    ContinueCheck.Name = "ContinueCheck";
    ContinueCheck.Size = new Size(113, 19);
    ContinueCheck.TabIndex = 7;
    ContinueCheck.Text = "Continue on Fail";
    ContinueCheck.UseVisualStyleBackColor = true;
    // 
    // label6
    // 
    label6.AutoSize = true;
    label6.Location = new Point(6, 251);
    label6.Name = "label6";
    label6.Size = new Size(58, 15);
    label6.TabIndex = 6;
    label6.Text = "XML Data";
    // 
    // XMLOpBox
    // 
    XMLOpBox.Location = new Point(5, 268);
    XMLOpBox.Margin = new Padding(3, 2, 3, 2);
    XMLOpBox.Multiline = true;
    XMLOpBox.Name = "XMLOpBox";
    XMLOpBox.ReadOnly = true;
    XMLOpBox.Size = new Size(322, 67);
    XMLOpBox.TabIndex = 5;
    // 
    // groupBox1
    // 
    groupBox1.Controls.Add(OpParamLabel1);
    groupBox1.Controls.Add(OpParamBox6);
    groupBox1.Controls.Add(OpParamBox5);
    groupBox1.Controls.Add(OpParamBox4);
    groupBox1.Controls.Add(OpParamBox3);
    groupBox1.Controls.Add(OpParamBox1);
    groupBox1.Controls.Add(OpParamBox2);
    groupBox1.Controls.Add(OpParamLabel6);
    groupBox1.Controls.Add(OpParamLabel5);
    groupBox1.Controls.Add(OpParamLabel4);
    groupBox1.Controls.Add(OpParamLabel2);
    groupBox1.Controls.Add(OpParamLabel3);
    groupBox1.Location = new Point(332, 22);
    groupBox1.Name = "groupBox1";
    groupBox1.Size = new Size(248, 312);
    groupBox1.TabIndex = 4;
    groupBox1.TabStop = false;
    groupBox1.Text = "Parameters";
    // 
    // OpParamLabel1
    // 
    OpParamLabel1.AutoSize = true;
    OpParamLabel1.Location = new Point(44, 28);
    OpParamLabel1.Name = "OpParamLabel1";
    OpParamLabel1.Size = new Size(91, 15);
    OpParamLabel1.TabIndex = 2;
    OpParamLabel1.Text = "OpParamLabel1";
    OpParamLabel1.Visible = false;
    // 
    // OpParamBox5
    // 
    OpParamBox5.BorderStyle = BorderStyle.FixedSingle;
    OpParamBox5.Location = new Point(44, 220);
    OpParamBox5.Name = "OpParamBox5";
    OpParamBox5.ReadOnly = true;
    OpParamBox5.Size = new Size(151, 23);
    OpParamBox5.TabIndex = 3;
    OpParamBox5.Visible = false;
    // 
    // OpParamBox4
    // 
    OpParamBox4.BorderStyle = BorderStyle.FixedSingle;
    OpParamBox4.Location = new Point(44, 176);
    OpParamBox4.Name = "OpParamBox4";
    OpParamBox4.ReadOnly = true;
    OpParamBox4.Size = new Size(151, 23);
    OpParamBox4.TabIndex = 3;
    OpParamBox4.Visible = false;
    // 
    // OpParamBox3
    // 
    OpParamBox3.BorderStyle = BorderStyle.FixedSingle;
    OpParamBox3.Location = new Point(44, 134);
    OpParamBox3.Name = "OpParamBox3";
    OpParamBox3.ReadOnly = true;
    OpParamBox3.Size = new Size(151, 23);
    OpParamBox3.TabIndex = 3;
    OpParamBox3.Visible = false;
    // 
    // OpParamBox1
    // 
    OpParamBox1.BorderStyle = BorderStyle.FixedSingle;
    OpParamBox1.Location = new Point(44, 46);
    OpParamBox1.Name = "OpParamBox1";
    OpParamBox1.ReadOnly = true;
    OpParamBox1.Size = new Size(151, 23);
    OpParamBox1.TabIndex = 3;
    OpParamBox1.Visible = false;
    // 
    // OpParamBox2
    // 
    OpParamBox2.BorderStyle = BorderStyle.FixedSingle;
    OpParamBox2.Location = new Point(44, 90);
    OpParamBox2.Name = "OpParamBox2";
    OpParamBox2.ReadOnly = true;
    OpParamBox2.Size = new Size(151, 23);
    OpParamBox2.TabIndex = 3;
    OpParamBox2.Visible = false;
    // 
    // OpParamLabel5
    // 
    OpParamLabel5.AutoSize = true;
    OpParamLabel5.Location = new Point(44, 202);
    OpParamLabel5.Name = "OpParamLabel5";
    OpParamLabel5.Size = new Size(91, 15);
    OpParamLabel5.TabIndex = 2;
    OpParamLabel5.Text = "OpParamLabel5";
    OpParamLabel5.Visible = false;
    // 
    // OpParamLabel4
    // 
    OpParamLabel4.AutoSize = true;
    OpParamLabel4.Location = new Point(44, 158);
    OpParamLabel4.Name = "OpParamLabel4";
    OpParamLabel4.Size = new Size(91, 15);
    OpParamLabel4.TabIndex = 2;
    OpParamLabel4.Text = "OpParamLabel4";
    OpParamLabel4.Visible = false;
    // 
    // OpParamLabel2
    // 
    OpParamLabel2.AutoSize = true;
    OpParamLabel2.Location = new Point(44, 72);
    OpParamLabel2.Name = "OpParamLabel2";
    OpParamLabel2.Size = new Size(91, 15);
    OpParamLabel2.TabIndex = 2;
    OpParamLabel2.Text = "OpParamLabel2";
    OpParamLabel2.Visible = false;
    // 
    // OpParamLabel3
    // 
    OpParamLabel3.AutoSize = true;
    OpParamLabel3.Location = new Point(44, 116);
    OpParamLabel3.Name = "OpParamLabel3";
    OpParamLabel3.Size = new Size(91, 15);
    OpParamLabel3.TabIndex = 2;
    OpParamLabel3.Text = "OpParamLabel3";
    OpParamLabel3.Visible = false;
    // 
    // OpTypeBox
    // 
    OpTypeBox.BorderStyle = BorderStyle.FixedSingle;
    OpTypeBox.Location = new Point(6, 75);
    OpTypeBox.Name = "OpTypeBox";
    OpTypeBox.ReadOnly = true;
    OpTypeBox.Size = new Size(151, 23);
    OpTypeBox.TabIndex = 1;
    // 
    // label3
    // 
    label3.AutoSize = true;
    label3.Location = new Point(6, 57);
    label3.Name = "label3";
    label3.Size = new Size(88, 15);
    label3.TabIndex = 0;
    label3.Text = "Operation Type";
    // 
    // SpecDataBox
    // 
    SpecDataBox.Anchor =  AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    SpecDataBox.Controls.Add(SpecTypeBox);
    SpecDataBox.Controls.Add(label5);
    SpecDataBox.Controls.Add(SpecNameBox);
    SpecDataBox.Controls.Add(label4);
    SpecDataBox.Controls.Add(EditButton);
    SpecDataBox.Controls.Add(ExecuteButton);
    SpecDataBox.Controls.Add(ChooseSpecButton);
    SpecDataBox.Location = new Point(202, 12);
    SpecDataBox.Name = "SpecDataBox";
    SpecDataBox.Size = new Size(586, 80);
    SpecDataBox.TabIndex = 5;
    SpecDataBox.TabStop = false;
    SpecDataBox.Text = "Spec Data";
    // 
    // SpecTypeBox
    // 
    SpecTypeBox.BorderStyle = BorderStyle.FixedSingle;
    SpecTypeBox.Location = new Point(163, 51);
    SpecTypeBox.Name = "SpecTypeBox";
    SpecTypeBox.ReadOnly = true;
    SpecTypeBox.Size = new Size(59, 23);
    SpecTypeBox.TabIndex = 3;
    // 
    // label5
    // 
    label5.AutoSize = true;
    label5.Location = new Point(163, 33);
    label5.Name = "label5";
    label5.Size = new Size(32, 15);
    label5.TabIndex = 2;
    label5.Text = "Type";
    // 
    // SpecNameBox
    // 
    SpecNameBox.BorderStyle = BorderStyle.FixedSingle;
    SpecNameBox.Location = new Point(6, 51);
    SpecNameBox.Name = "SpecNameBox";
    SpecNameBox.ReadOnly = true;
    SpecNameBox.Size = new Size(151, 23);
    SpecNameBox.TabIndex = 3;
    // 
    // label4
    // 
    label4.AutoSize = true;
    label4.Location = new Point(6, 33);
    label4.Name = "label4";
    label4.Size = new Size(39, 15);
    label4.TabIndex = 2;
    label4.Text = "Name";
    // 
    // EditButton
    // 
    EditButton.Enabled = false;
    EditButton.Location = new Point(259, 33);
    EditButton.Name = "EditButton";
    EditButton.Size = new Size(100, 31);
    EditButton.TabIndex = 0;
    EditButton.Text = "Edit";
    EditButton.UseVisualStyleBackColor = true;
    EditButton.Click += EditButton_Click;
    // 
    // ExecuteButton
    // 
    ExecuteButton.Enabled = false;
    ExecuteButton.Location = new Point(364, 33);
    ExecuteButton.Name = "ExecuteButton";
    ExecuteButton.Size = new Size(100, 31);
    ExecuteButton.TabIndex = 0;
    ExecuteButton.Text = "Execute";
    ExecuteButton.UseVisualStyleBackColor = true;
    ExecuteButton.Click += ExecuteButton_Click;
    // 
    // ChooseSpecButton
    // 
    ChooseSpecButton.Location = new Point(469, 32);
    ChooseSpecButton.Name = "ChooseSpecButton";
    ChooseSpecButton.Size = new Size(100, 31);
    ChooseSpecButton.TabIndex = 0;
    ChooseSpecButton.Text = "Choose Spec";
    ChooseSpecButton.UseVisualStyleBackColor = true;
    ChooseSpecButton.Click += ChooseSpecButton_Click;
    // 
    // StrategyNameBox
    // 
    StrategyNameBox.Items.AddRange(new object[] { "default" });
    StrategyNameBox.Location = new Point(12, 27);
    StrategyNameBox.Name = "StrategyNameBox";
    StrategyNameBox.Size = new Size(184, 23);
    StrategyNameBox.TabIndex = 6;
    // 
    // label2
    // 
    label2.AutoSize = true;
    label2.Location = new Point(12, 9);
    label2.Name = "label2";
    label2.Size = new Size(50, 15);
    label2.TabIndex = 7;
    label2.Text = "Strategy";
    // 
    // ParseOperationsCheck
    // 
    ParseOperationsCheck.AutoSize = true;
    ParseOperationsCheck.Location = new Point(16, 56);
    ParseOperationsCheck.Name = "ParseOperationsCheck";
    ParseOperationsCheck.Size = new Size(120, 19);
    ParseOperationsCheck.TabIndex = 8;
    ParseOperationsCheck.Text = "Parse Operations?";
    ParseOperationsCheck.UseVisualStyleBackColor = true;
    // 
    // OperationContextMenuStrip
    // 
    OperationContextMenuStrip.Items.AddRange(new ToolStripItem[] { EditMenuItemContextMenuStrip });
    OperationContextMenuStrip.Name = "OperationContextMenuStrip";
    OperationContextMenuStrip.RenderMode = ToolStripRenderMode.Professional;
    OperationContextMenuStrip.Size = new Size(95, 26);
    // 
    // EditMenuItemContextMenuStrip
    // 
    EditMenuItemContextMenuStrip.Name = "EditMenuItemContextMenuStrip";
    EditMenuItemContextMenuStrip.Size = new Size(94, 22);
    EditMenuItemContextMenuStrip.Text = "Edit";
    // 
    // OpParamLabel6
    // 
    OpParamLabel6.AutoSize = true;
    OpParamLabel6.Location = new Point(44, 246);
    OpParamLabel6.Name = "OpParamLabel6";
    OpParamLabel6.Size = new Size(91, 15);
    OpParamLabel6.TabIndex = 2;
    OpParamLabel6.Text = "OpParamLabel6";
    OpParamLabel6.Visible = false;
    // 
    // OpParamBox6
    // 
    OpParamBox6.BorderStyle = BorderStyle.FixedSingle;
    OpParamBox6.Location = new Point(44, 264);
    OpParamBox6.Name = "OpParamBox6";
    OpParamBox6.ReadOnly = true;
    OpParamBox6.Size = new Size(151, 23);
    OpParamBox6.TabIndex = 3;
    OpParamBox6.Visible = false;
    // 
    // ExportButton
    // 
    ExportButton.Location = new Point(12, 408);
    ExportButton.Name = "ExportButton";
    ExportButton.Size = new Size(184, 30);
    ExportButton.TabIndex = 10;
    ExportButton.Text = "Export To XML";
    ExportButton.UseVisualStyleBackColor = true;
    ExportButton.Click += ExportButton_Click;
    // 
    // OperationForm
    // 
    AutoScaleDimensions = new SizeF(7F, 15F);
    AutoScaleMode = AutoScaleMode.Font;
    ClientSize = new Size(800, 450);
    Controls.Add(ExportButton);
    Controls.Add(ParseOperationsCheck);
    Controls.Add(label2);
    Controls.Add(StrategyNameBox);
    Controls.Add(SpecDataBox);
    Controls.Add(OpDataBox);
    Controls.Add(label1);
    Controls.Add(ReloadButton);
    Controls.Add(OperationTreeView);
    FormBorderStyle = FormBorderStyle.FixedSingle;
    Name = "OperationForm";
    Text = "Operations";
    OpDataBox.ResumeLayout(false);
    OpDataBox.PerformLayout();
    groupBox1.ResumeLayout(false);
    groupBox1.PerformLayout();
    SpecDataBox.ResumeLayout(false);
    SpecDataBox.PerformLayout();
    OperationContextMenuStrip.ResumeLayout(false);
    ResumeLayout(false);
    PerformLayout();
  }

  #endregion

  private TreeView OperationTreeView;
  private Button ReloadButton;
  private Label label1;
  private GroupBox OpDataBox;
  private GroupBox SpecDataBox;
  private ComboBox StrategyNameBox;
  private TextBox OpTypeBox;
  private Label label3;
  private Label label2;
  private TextBox SpecNameBox;
  private Label label4;
  private Button ChooseSpecButton;
  private CheckBox ParseOperationsCheck;
  private TextBox OpParamBox3;
  private TextBox OpParamBox2;
  private Label OpParamLabel3;
  private Label OpParamLabel2;
  private TextBox OpParamBox1;
  private Label OpParamLabel1;
  private GroupBox groupBox1;
  private TextBox SpecTypeBox;
  private Label label5;
  private TextBox XMLOpBox;
  private TextBox OpParamBox5;
  private TextBox OpParamBox4;
  private Label OpParamLabel5;
  private Label OpParamLabel4;
  private Button ExecuteButton;
  private Button EditButton;
  private Label label6;
  private CheckBox SkipCheck;
  private CheckBox ContinueCheck;
  private ContextMenuStrip OperationContextMenuStrip;
  private ToolStripMenuItem EditMenuItemContextMenuStrip;
  private TextBox OpParamBox6;
  private Label OpParamLabel6;
  private Button ExportButton;
}
