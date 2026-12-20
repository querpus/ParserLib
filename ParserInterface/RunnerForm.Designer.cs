namespace ParserInterface;

partial class RunnerForm
{
  /// <summary>
  /// Required designer variable.
  /// </summary>
  private System.ComponentModel.IContainer components = null;

  /// <summary>
  /// Clean up any resources being used.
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
  /// Required method for Designer support - do not modify
  /// the contents of this method with the code editor.
  /// </summary>
  private void InitializeComponent ()
  {
    components = new Container();
    ComponentResourceManager resources = new ComponentResourceManager(typeof(RunnerForm));
    OpTreeView = new TreeView();
    TreeViewImageList = new ImageList(components);
    label1 = new Label();
    SpecBox = new TextBox();
    AdvanceButton = new Button();
    ConsoleBox = new RichTextBox();
    label2 = new Label();
    InputFilePathCombo = new ComboBox();
    label3 = new Label();
    label4 = new Label();
    CurrentOpBox = new TextBox();
    label5 = new Label();
    label6 = new Label();
    StrategyBox = new TextBox();
    InitializeButton = new Button();
    LastStatusBox = new TextBox();
    label7 = new Label();
    CloseButton = new Button();
    BrowseButton = new Button();
    ResetButton = new Button();
    OpenInputFileDialog = new OpenFileDialog();
    SuspendLayout();
    // 
    // OpTreeView
    // 
    OpTreeView.Location = new Point(12, 128);
    OpTreeView.Name = "OpTreeView";
    OpTreeView.Size = new Size(132, 310);
    OpTreeView.StateImageList = TreeViewImageList;
    OpTreeView.TabIndex = 0;
    // 
    // TreeViewImageList
    // 
    TreeViewImageList.ColorDepth = ColorDepth.Depth32Bit;
    TreeViewImageList.ImageStream = (ImageListStreamer) resources.GetObject("TreeViewImageList.ImageStream");
    TreeViewImageList.TransparentColor = Color.Transparent;
    TreeViewImageList.Images.SetKeyName(0, "Error");
    TreeViewImageList.Images.SetKeyName(1, "Unknown");
    TreeViewImageList.Images.SetKeyName(2, "Info");
    TreeViewImageList.Images.SetKeyName(3, "Pass");
    TreeViewImageList.Images.SetKeyName(4, "End");
    TreeViewImageList.Images.SetKeyName(5, "Next");
    // 
    // label1
    // 
    label1.AutoSize = true;
    label1.Location = new Point(12, 9);
    label1.Name = "label1";
    label1.Size = new Size(74, 15);
    label1.TabIndex = 1;
    label1.Text = "Spec Loaded";
    // 
    // SpecBox
    // 
    SpecBox.Enabled = false;
    SpecBox.Location = new Point(12, 27);
    SpecBox.Name = "SpecBox";
    SpecBox.ReadOnly = true;
    SpecBox.Size = new Size(132, 23);
    SpecBox.TabIndex = 2;
    // 
    // AdvanceButton
    // 
    AdvanceButton.Enabled = false;
    AdvanceButton.Location = new Point(659, 128);
    AdvanceButton.Name = "AdvanceButton";
    AdvanceButton.Size = new Size(131, 35);
    AdvanceButton.TabIndex = 3;
    AdvanceButton.Text = "Advance";
    AdvanceButton.UseVisualStyleBackColor = true;
    AdvanceButton.Click += AdvanceButton_Click;
    // 
    // ConsoleBox
    // 
    ConsoleBox.Location = new Point(150, 128);
    ConsoleBox.Name = "ConsoleBox";
    ConsoleBox.ReadOnly = true;
    ConsoleBox.Size = new Size(503, 310);
    ConsoleBox.TabIndex = 4;
    ConsoleBox.Text = "";
    // 
    // label2
    // 
    label2.AutoSize = true;
    label2.Location = new Point(150, 110);
    label2.Name = "label2";
    label2.Size = new Size(91, 15);
    label2.TabIndex = 5;
    label2.Text = "Console Output";
    // 
    // InputFilePathCombo
    // 
    InputFilePathCombo.FormattingEnabled = true;
    InputFilePathCombo.Location = new Point(150, 27);
    InputFilePathCombo.Name = "InputFilePathCombo";
    InputFilePathCombo.Size = new Size(503, 23);
    InputFilePathCombo.TabIndex = 6;
    // 
    // label3
    // 
    label3.AutoSize = true;
    label3.Location = new Point(150, 9);
    label3.Name = "label3";
    label3.Size = new Size(83, 15);
    label3.TabIndex = 1;
    label3.Text = "Input File Path";
    // 
    // label4
    // 
    label4.AutoSize = true;
    label4.Location = new Point(12, 110);
    label4.Name = "label4";
    label4.Size = new Size(65, 15);
    label4.TabIndex = 5;
    label4.Text = "Operations";
    // 
    // CurrentOpBox
    // 
    CurrentOpBox.Location = new Point(150, 71);
    CurrentOpBox.Name = "CurrentOpBox";
    CurrentOpBox.ReadOnly = true;
    CurrentOpBox.Size = new Size(158, 23);
    CurrentOpBox.TabIndex = 7;
    // 
    // label5
    // 
    label5.AutoSize = true;
    label5.Location = new Point(150, 53);
    label5.Name = "label5";
    label5.Size = new Size(103, 15);
    label5.TabIndex = 1;
    label5.Text = "Current Operation";
    // 
    // label6
    // 
    label6.AutoSize = true;
    label6.Location = new Point(12, 53);
    label6.Name = "label6";
    label6.Size = new Size(93, 15);
    label6.TabIndex = 1;
    label6.Text = "Current Strategy";
    // 
    // StrategyBox
    // 
    StrategyBox.Location = new Point(12, 71);
    StrategyBox.Name = "StrategyBox";
    StrategyBox.Size = new Size(132, 23);
    StrategyBox.TabIndex = 7;
    // 
    // InitializeButton
    // 
    InitializeButton.Location = new Point(659, 64);
    InitializeButton.Name = "InitializeButton";
    InitializeButton.Size = new Size(131, 35);
    InitializeButton.TabIndex = 8;
    InitializeButton.Text = "Initialize";
    InitializeButton.UseVisualStyleBackColor = true;
    InitializeButton.Click += InitializeButton_Click;
    // 
    // LastStatusBox
    // 
    LastStatusBox.Location = new Point(342, 71);
    LastStatusBox.Name = "LastStatusBox";
    LastStatusBox.ReadOnly = true;
    LastStatusBox.Size = new Size(289, 23);
    LastStatusBox.TabIndex = 9;
    LastStatusBox.TextChanged += LastStatusBox_TextChanged;
    // 
    // label7
    // 
    label7.AutoSize = true;
    label7.Location = new Point(342, 53);
    label7.Name = "label7";
    label7.Size = new Size(63, 15);
    label7.TabIndex = 10;
    label7.Text = "Last Status";
    // 
    // CloseButton
    // 
    CloseButton.Location = new Point(659, 403);
    CloseButton.Name = "CloseButton";
    CloseButton.Size = new Size(131, 35);
    CloseButton.TabIndex = 11;
    CloseButton.Text = "Close";
    CloseButton.UseVisualStyleBackColor = true;
    CloseButton.Click += CloseButton_Click;
    // 
    // BrowseButton
    // 
    BrowseButton.Location = new Point(659, 20);
    BrowseButton.Name = "BrowseButton";
    BrowseButton.Size = new Size(131, 35);
    BrowseButton.TabIndex = 8;
    BrowseButton.Text = "Browse";
    BrowseButton.UseVisualStyleBackColor = true;
    BrowseButton.Click += BrowseButton_Click;
    // 
    // ResetButton
    // 
    ResetButton.Enabled = false;
    ResetButton.Location = new Point(659, 169);
    ResetButton.Name = "ResetButton";
    ResetButton.Size = new Size(131, 35);
    ResetButton.TabIndex = 12;
    ResetButton.Text = "Reset";
    ResetButton.UseVisualStyleBackColor = true;
    ResetButton.Click += ResetButton_Click;
    // 
    // OpenInputFileDialog
    // 
    OpenInputFileDialog.AddExtension = false;
    OpenInputFileDialog.Filter = "All Files|*.*";
    OpenInputFileDialog.OkRequiresInteraction = true;
    OpenInputFileDialog.ShowPreview = true;
    OpenInputFileDialog.Title = "Select Input File";
    // 
    // RunnerForm
    // 
    AcceptButton = InitializeButton;
    AutoScaleDimensions = new SizeF(7F, 15F);
    AutoScaleMode = AutoScaleMode.Font;
    CancelButton = CloseButton;
    ClientSize = new Size(800, 450);
    Controls.Add(ResetButton);
    Controls.Add(CloseButton);
    Controls.Add(label7);
    Controls.Add(LastStatusBox);
    Controls.Add(BrowseButton);
    Controls.Add(InitializeButton);
    Controls.Add(StrategyBox);
    Controls.Add(CurrentOpBox);
    Controls.Add(InputFilePathCombo);
    Controls.Add(label4);
    Controls.Add(label2);
    Controls.Add(ConsoleBox);
    Controls.Add(AdvanceButton);
    Controls.Add(SpecBox);
    Controls.Add(label3);
    Controls.Add(label6);
    Controls.Add(label5);
    Controls.Add(label1);
    Controls.Add(OpTreeView);
    FormBorderStyle = FormBorderStyle.FixedToolWindow;
    MaximizeBox = false;
    MinimizeBox = false;
    Name = "RunnerForm";
    ShowInTaskbar = false;
    SizeGripStyle = SizeGripStyle.Hide;
    StartPosition = FormStartPosition.CenterParent;
    Text = "XParser Executor";
    TopMost = true;
    Load += RunnerForm_Load;
    ResumeLayout(false);
    PerformLayout();
  }

  #endregion

  private TreeView OpTreeView;
  private Label label1;
  private TextBox SpecBox;
  private Button AdvanceButton;
  private RichTextBox ConsoleBox;
  private Label label2;
  private ComboBox InputFilePathCombo;
  private Label label3;
  private Label label4;
  private TextBox CurrentOpBox;
  private Label label5;
  private Label label6;
  private TextBox StrategyBox;
  private Button InitializeButton;
  private TextBox LastStatusBox;
  private Label label7;
  private Button CloseButton;
  private Button BrowseButton;
  private Button ResetButton;
  private OpenFileDialog OpenInputFileDialog;
  private ImageList TreeViewImageList;
}