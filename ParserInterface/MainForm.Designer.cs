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
    SpecNameBox = new TextBox();
    label4 = new Label();
    ChooseSpecButton = new Button();
    StrategyNameBox = new ComboBox();
    label2 = new Label();
    ParseOperationsCheck = new CheckBox();
    label5 = new Label();
    SpecTypeBox = new TextBox();
    OpDataBox.SuspendLayout();
    groupBox1.SuspendLayout();
    SpecDataBox.SuspendLayout();
    SuspendLayout();
    // 
    // OperationTreeView
    // 
    OperationTreeView.Location = new Point(12, 103);
    OperationTreeView.Name = "OperationTreeView";
    OperationTreeView.Size = new Size(184, 335);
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
    // groupBox1
    // 
    groupBox1.Controls.Add(OpParamLabel1);
    groupBox1.Controls.Add(OpParamBox3);
    groupBox1.Controls.Add(OpParamBox1);
    groupBox1.Controls.Add(OpParamBox2);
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
    OpParamLabel1.Size = new Size(57, 15);
    OpParamLabel1.TabIndex = 2;
    OpParamLabel1.Text = "Input Key";
    OpParamLabel1.Visible = false;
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
    // OpParamLabel2
    // 
    OpParamLabel2.AutoSize = true;
    OpParamLabel2.Location = new Point(44, 72);
    OpParamLabel2.Name = "OpParamLabel2";
    OpParamLabel2.Size = new Size(57, 15);
    OpParamLabel2.TabIndex = 2;
    OpParamLabel2.Text = "Input Key";
    OpParamLabel2.Visible = false;
    // 
    // OpParamLabel3
    // 
    OpParamLabel3.AutoSize = true;
    OpParamLabel3.Location = new Point(44, 116);
    OpParamLabel3.Name = "OpParamLabel3";
    OpParamLabel3.Size = new Size(57, 15);
    OpParamLabel3.TabIndex = 2;
    OpParamLabel3.Text = "Input Key";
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
    SpecDataBox.Controls.Add(SpecTypeBox);
    SpecDataBox.Controls.Add(label5);
    SpecDataBox.Controls.Add(SpecNameBox);
    SpecDataBox.Controls.Add(label4);
    SpecDataBox.Controls.Add(ChooseSpecButton);
    SpecDataBox.Location = new Point(202, 12);
    SpecDataBox.Name = "SpecDataBox";
    SpecDataBox.Size = new Size(586, 80);
    SpecDataBox.TabIndex = 5;
    SpecDataBox.TabStop = false;
    SpecDataBox.Text = "Spec Data";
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
    // label5
    // 
    label5.AutoSize = true;
    label5.Location = new Point(163, 33);
    label5.Name = "label5";
    label5.Size = new Size(32, 15);
    label5.TabIndex = 2;
    label5.Text = "Type";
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
    // OperationForm
    // 
    AutoScaleDimensions = new SizeF(7F, 15F);
    AutoScaleMode = AutoScaleMode.Font;
    ClientSize = new Size(800, 450);
    Controls.Add(ParseOperationsCheck);
    Controls.Add(label2);
    Controls.Add(StrategyNameBox);
    Controls.Add(SpecDataBox);
    Controls.Add(OpDataBox);
    Controls.Add(label1);
    Controls.Add(ReloadButton);
    Controls.Add(OperationTreeView);
    FormBorderStyle = FormBorderStyle.FixedSingle;
    FormRevealMode = FormRevealMode.Deferred;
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
}
