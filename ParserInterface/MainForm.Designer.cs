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
    OperationTreeView = new TreeView();
    ReloadButton = new Button();
    label1 = new Label();
    OpDataBox = new GroupBox();
    groupBox1 = new GroupBox();
    OpParamLabel1 = new Label();
    OpParamBox3 = new TextBox();
    OpParamBox1 = new TextBox();
    OpParamBox2 = new TextBox();
    OpParamLabel2 = new Label();
    OpParamLabel3 = new Label();
    OpTypeBox = new TextBox();
    label3 = new Label();
    SpecDataBox = new GroupBox();
    SpecTypeBox = new TextBox();
    label5 = new Label();
    SpecNameBox = new TextBox();
    label4 = new Label();
    ChooseSpecButton = new Button();
    StrategyNameBox = new ComboBox();
    label2 = new Label();
    ParseOperationsCheck = new CheckBox();
    OpParamLabel4 = new Label();
    OpParamBox4 = new TextBox();
    OpParamLabel5 = new Label();
    OpParamBox5 = new TextBox();
    XMLOpBox = new TextBox();
    ExecuteButton = new Button();
    EditButton = new Button();
    OpDataBox.SuspendLayout();
    groupBox1.SuspendLayout();
    SpecDataBox.SuspendLayout();
    SuspendLayout();
    // 
    // OperationTreeView
    // 
    OperationTreeView.Anchor =  AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
    OperationTreeView.Location = new Point(14, 137);
    OperationTreeView.Margin = new Padding(3, 4, 3, 4);
    OperationTreeView.Name = "OperationTreeView";
    OperationTreeView.Size = new Size(210, 445);
    OperationTreeView.TabIndex = 0;
    OperationTreeView.AfterSelect += OperationTreeView_AfterSelect;
    // 
    // ReloadButton
    // 
    ReloadButton.Location = new Point(138, 99);
    ReloadButton.Margin = new Padding(3, 4, 3, 4);
    ReloadButton.Name = "ReloadButton";
    ReloadButton.Size = new Size(86, 31);
    ReloadButton.TabIndex = 1;
    ReloadButton.Text = "Reload";
    ReloadButton.UseVisualStyleBackColor = true;
    ReloadButton.Click += ReloadButton_Click;
    // 
    // label1
    // 
    label1.AutoSize = true;
    label1.Location = new Point(14, 104);
    label1.Name = "label1";
    label1.Size = new Size(108, 20);
    label1.TabIndex = 2;
    label1.Text = "Operations List";
    // 
    // OpDataBox
    // 
    OpDataBox.Anchor =  AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
    OpDataBox.Controls.Add(XMLOpBox);
    OpDataBox.Controls.Add(groupBox1);
    OpDataBox.Controls.Add(OpTypeBox);
    OpDataBox.Controls.Add(label3);
    OpDataBox.Location = new Point(231, 131);
    OpDataBox.Margin = new Padding(3, 4, 3, 4);
    OpDataBox.Name = "OpDataBox";
    OpDataBox.Padding = new Padding(3, 4, 3, 4);
    OpDataBox.Size = new Size(670, 453);
    OpDataBox.TabIndex = 4;
    OpDataBox.TabStop = false;
    OpDataBox.Text = "Operation Data";
    // 
    // groupBox1
    // 
    groupBox1.Controls.Add(OpParamLabel1);
    groupBox1.Controls.Add(OpParamBox5);
    groupBox1.Controls.Add(OpParamBox4);
    groupBox1.Controls.Add(OpParamBox3);
    groupBox1.Controls.Add(OpParamBox1);
    groupBox1.Controls.Add(OpParamBox2);
    groupBox1.Controls.Add(OpParamLabel5);
    groupBox1.Controls.Add(OpParamLabel4);
    groupBox1.Controls.Add(OpParamLabel2);
    groupBox1.Controls.Add(OpParamLabel3);
    groupBox1.Location = new Point(379, 29);
    groupBox1.Margin = new Padding(3, 4, 3, 4);
    groupBox1.Name = "groupBox1";
    groupBox1.Padding = new Padding(3, 4, 3, 4);
    groupBox1.Size = new Size(283, 416);
    groupBox1.TabIndex = 4;
    groupBox1.TabStop = false;
    groupBox1.Text = "Parameters";
    // 
    // OpParamLabel1
    // 
    OpParamLabel1.AutoSize = true;
    OpParamLabel1.Location = new Point(50, 37);
    OpParamLabel1.Name = "OpParamLabel1";
    OpParamLabel1.Size = new Size(71, 20);
    OpParamLabel1.TabIndex = 2;
    OpParamLabel1.Text = "Input Key";
    OpParamLabel1.Visible = false;
    // 
    // OpParamBox3
    // 
    OpParamBox3.BorderStyle = BorderStyle.FixedSingle;
    OpParamBox3.Location = new Point(50, 179);
    OpParamBox3.Margin = new Padding(3, 4, 3, 4);
    OpParamBox3.Name = "OpParamBox3";
    OpParamBox3.ReadOnly = true;
    OpParamBox3.Size = new Size(172, 27);
    OpParamBox3.TabIndex = 3;
    OpParamBox3.Visible = false;
    // 
    // OpParamBox1
    // 
    OpParamBox1.BorderStyle = BorderStyle.FixedSingle;
    OpParamBox1.Location = new Point(50, 61);
    OpParamBox1.Margin = new Padding(3, 4, 3, 4);
    OpParamBox1.Name = "OpParamBox1";
    OpParamBox1.ReadOnly = true;
    OpParamBox1.Size = new Size(172, 27);
    OpParamBox1.TabIndex = 3;
    OpParamBox1.Visible = false;
    // 
    // OpParamBox2
    // 
    OpParamBox2.BorderStyle = BorderStyle.FixedSingle;
    OpParamBox2.Location = new Point(50, 120);
    OpParamBox2.Margin = new Padding(3, 4, 3, 4);
    OpParamBox2.Name = "OpParamBox2";
    OpParamBox2.ReadOnly = true;
    OpParamBox2.Size = new Size(172, 27);
    OpParamBox2.TabIndex = 3;
    OpParamBox2.Visible = false;
    // 
    // OpParamLabel2
    // 
    OpParamLabel2.AutoSize = true;
    OpParamLabel2.Location = new Point(50, 96);
    OpParamLabel2.Name = "OpParamLabel2";
    OpParamLabel2.Size = new Size(71, 20);
    OpParamLabel2.TabIndex = 2;
    OpParamLabel2.Text = "Input Key";
    OpParamLabel2.Visible = false;
    // 
    // OpParamLabel3
    // 
    OpParamLabel3.AutoSize = true;
    OpParamLabel3.Location = new Point(50, 155);
    OpParamLabel3.Name = "OpParamLabel3";
    OpParamLabel3.Size = new Size(71, 20);
    OpParamLabel3.TabIndex = 2;
    OpParamLabel3.Text = "Input Key";
    OpParamLabel3.Visible = false;
    // 
    // OpTypeBox
    // 
    OpTypeBox.BorderStyle = BorderStyle.FixedSingle;
    OpTypeBox.Location = new Point(7, 100);
    OpTypeBox.Margin = new Padding(3, 4, 3, 4);
    OpTypeBox.Name = "OpTypeBox";
    OpTypeBox.ReadOnly = true;
    OpTypeBox.Size = new Size(172, 27);
    OpTypeBox.TabIndex = 1;
    // 
    // label3
    // 
    label3.AutoSize = true;
    label3.Location = new Point(7, 76);
    label3.Name = "label3";
    label3.Size = new Size(111, 20);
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
    SpecDataBox.Location = new Point(231, 16);
    SpecDataBox.Margin = new Padding(3, 4, 3, 4);
    SpecDataBox.Name = "SpecDataBox";
    SpecDataBox.Padding = new Padding(3, 4, 3, 4);
    SpecDataBox.Size = new Size(670, 107);
    SpecDataBox.TabIndex = 5;
    SpecDataBox.TabStop = false;
    SpecDataBox.Text = "Spec Data";
    // 
    // SpecTypeBox
    // 
    SpecTypeBox.BorderStyle = BorderStyle.FixedSingle;
    SpecTypeBox.Location = new Point(186, 68);
    SpecTypeBox.Margin = new Padding(3, 4, 3, 4);
    SpecTypeBox.Name = "SpecTypeBox";
    SpecTypeBox.ReadOnly = true;
    SpecTypeBox.Size = new Size(67, 27);
    SpecTypeBox.TabIndex = 3;
    // 
    // label5
    // 
    label5.AutoSize = true;
    label5.Location = new Point(186, 44);
    label5.Name = "label5";
    label5.Size = new Size(40, 20);
    label5.TabIndex = 2;
    label5.Text = "Type";
    // 
    // SpecNameBox
    // 
    SpecNameBox.BorderStyle = BorderStyle.FixedSingle;
    SpecNameBox.Location = new Point(7, 68);
    SpecNameBox.Margin = new Padding(3, 4, 3, 4);
    SpecNameBox.Name = "SpecNameBox";
    SpecNameBox.ReadOnly = true;
    SpecNameBox.Size = new Size(172, 27);
    SpecNameBox.TabIndex = 3;
    // 
    // label4
    // 
    label4.AutoSize = true;
    label4.Location = new Point(7, 44);
    label4.Name = "label4";
    label4.Size = new Size(49, 20);
    label4.TabIndex = 2;
    label4.Text = "Name";
    // 
    // ChooseSpecButton
    // 
    ChooseSpecButton.Location = new Point(536, 43);
    ChooseSpecButton.Margin = new Padding(3, 4, 3, 4);
    ChooseSpecButton.Name = "ChooseSpecButton";
    ChooseSpecButton.Size = new Size(114, 41);
    ChooseSpecButton.TabIndex = 0;
    ChooseSpecButton.Text = "Choose Spec";
    ChooseSpecButton.UseVisualStyleBackColor = true;
    ChooseSpecButton.Click += ChooseSpecButton_Click;
    // 
    // StrategyNameBox
    // 
    StrategyNameBox.Items.AddRange(new object[] { "default" });
    StrategyNameBox.Location = new Point(14, 36);
    StrategyNameBox.Margin = new Padding(3, 4, 3, 4);
    StrategyNameBox.Name = "StrategyNameBox";
    StrategyNameBox.Size = new Size(210, 28);
    StrategyNameBox.TabIndex = 6;
    // 
    // label2
    // 
    label2.AutoSize = true;
    label2.Location = new Point(14, 12);
    label2.Name = "label2";
    label2.Size = new Size(64, 20);
    label2.TabIndex = 7;
    label2.Text = "Strategy";
    // 
    // ParseOperationsCheck
    // 
    ParseOperationsCheck.AutoSize = true;
    ParseOperationsCheck.Location = new Point(18, 75);
    ParseOperationsCheck.Margin = new Padding(3, 4, 3, 4);
    ParseOperationsCheck.Name = "ParseOperationsCheck";
    ParseOperationsCheck.Size = new Size(149, 24);
    ParseOperationsCheck.TabIndex = 8;
    ParseOperationsCheck.Text = "Parse Operations?";
    ParseOperationsCheck.UseVisualStyleBackColor = true;
    // 
    // OpParamLabel4
    // 
    OpParamLabel4.AutoSize = true;
    OpParamLabel4.Location = new Point(50, 210);
    OpParamLabel4.Name = "OpParamLabel4";
    OpParamLabel4.Size = new Size(71, 20);
    OpParamLabel4.TabIndex = 2;
    OpParamLabel4.Text = "Input Key";
    OpParamLabel4.Visible = false;
    // 
    // OpParamBox4
    // 
    OpParamBox4.BorderStyle = BorderStyle.FixedSingle;
    OpParamBox4.Location = new Point(50, 234);
    OpParamBox4.Margin = new Padding(3, 4, 3, 4);
    OpParamBox4.Name = "OpParamBox4";
    OpParamBox4.ReadOnly = true;
    OpParamBox4.Size = new Size(172, 27);
    OpParamBox4.TabIndex = 3;
    OpParamBox4.Visible = false;
    // 
    // OpParamLabel5
    // 
    OpParamLabel5.AutoSize = true;
    OpParamLabel5.Location = new Point(50, 265);
    OpParamLabel5.Name = "OpParamLabel5";
    OpParamLabel5.Size = new Size(71, 20);
    OpParamLabel5.TabIndex = 2;
    OpParamLabel5.Text = "Input Key";
    OpParamLabel5.Visible = false;
    // 
    // OpParamBox5
    // 
    OpParamBox5.BorderStyle = BorderStyle.FixedSingle;
    OpParamBox5.Location = new Point(50, 289);
    OpParamBox5.Margin = new Padding(3, 4, 3, 4);
    OpParamBox5.Name = "OpParamBox5";
    OpParamBox5.ReadOnly = true;
    OpParamBox5.Size = new Size(172, 27);
    OpParamBox5.TabIndex = 3;
    OpParamBox5.Visible = false;
    // 
    // XMLOpBox
    // 
    XMLOpBox.Location = new Point(6, 357);
    XMLOpBox.Multiline = true;
    XMLOpBox.Name = "XMLOpBox";
    XMLOpBox.Size = new Size(367, 88);
    XMLOpBox.TabIndex = 5;
    // 
    // ExecuteButton
    // 
    ExecuteButton.Enabled = false;
    ExecuteButton.Location = new Point(416, 44);
    ExecuteButton.Margin = new Padding(3, 4, 3, 4);
    ExecuteButton.Name = "ExecuteButton";
    ExecuteButton.Size = new Size(114, 41);
    ExecuteButton.TabIndex = 0;
    ExecuteButton.Text = "Execute";
    ExecuteButton.UseVisualStyleBackColor = true;
    ExecuteButton.Click += ChooseSpecButton_Click;
    // 
    // EditButton
    // 
    EditButton.Enabled = false;
    EditButton.Location = new Point(296, 44);
    EditButton.Margin = new Padding(3, 4, 3, 4);
    EditButton.Name = "EditButton";
    EditButton.Size = new Size(114, 41);
    EditButton.TabIndex = 0;
    EditButton.Text = "Edit";
    EditButton.UseVisualStyleBackColor = true;
    EditButton.Click += ChooseSpecButton_Click;
    // 
    // OperationForm
    // 
    AutoScaleDimensions = new SizeF(8F, 20F);
    AutoScaleMode = AutoScaleMode.Font;
    ClientSize = new Size(914, 600);
    Controls.Add(ParseOperationsCheck);
    Controls.Add(label2);
    Controls.Add(StrategyNameBox);
    Controls.Add(SpecDataBox);
    Controls.Add(OpDataBox);
    Controls.Add(label1);
    Controls.Add(ReloadButton);
    Controls.Add(OperationTreeView);
    FormBorderStyle = FormBorderStyle.FixedSingle;
    Margin = new Padding(3, 4, 3, 4);
    Name = "OperationForm";
    Text = "Operations";
    OpDataBox.ResumeLayout(false);
    OpDataBox.PerformLayout();
    groupBox1.ResumeLayout(false);
    groupBox1.PerformLayout();
    SpecDataBox.ResumeLayout(false);
    SpecDataBox.PerformLayout();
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
}
