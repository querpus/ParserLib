using System.Drawing;

namespace ParserInterface;

partial class MainForm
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
    textBox1 = new TextBox();
    label3 = new Label();
    SpecDataBox = new GroupBox();
    SpecNameBox = new TextBox();
    label4 = new Label();
    ChooseSpecButton = new Button();
    StrategyNameBox = new ComboBox();
    label2 = new Label();
    ParseOperationsCheck = new CheckBox();
    OpDataBox.SuspendLayout();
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
    OpDataBox.Controls.Add(textBox1);
    OpDataBox.Controls.Add(label3);
    OpDataBox.Location = new Point(202, 98);
    OpDataBox.Name = "OpDataBox";
    OpDataBox.Size = new Size(586, 340);
    OpDataBox.TabIndex = 4;
    OpDataBox.TabStop = false;
    OpDataBox.Text = "Operation Data";
    // 
    // textBox1
    // 
    textBox1.BorderStyle = BorderStyle.FixedSingle;
    textBox1.Location = new Point(6, 75);
    textBox1.Name = "textBox1";
    textBox1.Size = new Size(151, 23);
    textBox1.TabIndex = 1;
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
    SpecNameBox.Location = new Point(6, 45);
    SpecNameBox.Name = "SpecNameBox";
    SpecNameBox.Size = new Size(151, 23);
    SpecNameBox.TabIndex = 3;
    // 
    // label4
    // 
    label4.AutoSize = true;
    label4.Location = new Point(6, 27);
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
    // MainForm
    // 
    AutoScaleDimensions = new SizeF(96F, 96F);
    AutoScaleMode = AutoScaleMode.Dpi;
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
    Name = "MainForm";
    Text = "MainForm";
    OpDataBox.ResumeLayout(false);
    OpDataBox.PerformLayout();
    SpecDataBox.ResumeLayout(false);
    SpecDataBox.PerformLayout();
    ResumeLayout(false);
    PerformLayout();
    components = new Container();
    bindingSource1 = new BindingSource(components);
    ((ISupportInitialize) bindingSource1).BeginInit();
    SuspendLayout();
    // 
    // MainForm
    // 
    AutoScaleDimensions = new SizeF(8F, 20F);
    AutoScaleMode = AutoScaleMode.Font;
    ClientSize = new Size(800, 450);
    Name = "MainForm";
    Text = "MainForm";
    ((ISupportInitialize) bindingSource1).EndInit();
    ResumeLayout(false);
  }

  #endregion

  private TreeView OperationTreeView;
  private Button ReloadButton;
  private Label label1;
  private GroupBox OpDataBox;
  private GroupBox SpecDataBox;
  private ComboBox StrategyNameBox;
  private TextBox textBox1;
  private Label label3;
  private Label label2;
  private TextBox SpecNameBox;
  private Label label4;
  private Button ChooseSpecButton;
  private CheckBox ParseOperationsCheck;
}
