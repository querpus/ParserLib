namespace ParserInterface;

partial class ChooseSpec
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
    SpecBox = new ListBox();
    LoadButton = new Button();
    ActualCancelButton = new Button();
    SuspendLayout();
    // 
    // SpecBox
    // 
    SpecBox.FormattingEnabled = true;
    SpecBox.Location = new System.Drawing.Point(12, 12);
    SpecBox.Name = "SpecBox";
    SpecBox.Size = new System.Drawing.Size(250, 334);
    SpecBox.TabIndex = 0;
    SpecBox.SelectedIndexChanged += SpecBox_SelectedIndexChanged;
    // 
    // LoadButton
    // 
    LoadButton.Enabled = false;
    LoadButton.Location = new System.Drawing.Point(187, 354);
    LoadButton.Name = "LoadButton";
    LoadButton.Size = new System.Drawing.Size(75, 23);
    LoadButton.TabIndex = 1;
    LoadButton.Text = "Load";
    LoadButton.UseVisualStyleBackColor = true;
    LoadButton.Click += LoadButton_Click;
    // 
    // CancelButton
    // 
    ActualCancelButton.Location = new System.Drawing.Point(12, 354);
    ActualCancelButton.Name = "CancelButton";
    ActualCancelButton.Size = new System.Drawing.Size(75, 23);
    ActualCancelButton.TabIndex = 2;
    ActualCancelButton.Text = "Cancel";
    ActualCancelButton.UseVisualStyleBackColor = true;
    ActualCancelButton.Click += CancelButton_Click;
    // 
    // ChooseSpec
    // 
    AcceptButton = LoadButton;
    AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
    AutoScaleMode = AutoScaleMode.Font;
    ClientSize = new System.Drawing.Size(274, 389);
    Controls.Add(ActualCancelButton);
    Controls.Add(LoadButton);
    Controls.Add(SpecBox);
    FormBorderStyle = FormBorderStyle.SizableToolWindow;
    Name = "ChooseSpec";
    ShowInTaskbar = false;
    StartPosition = FormStartPosition.CenterParent;
    Text = "Choose a Spec...";
    Load += ChooseSpec_Load;
    ResumeLayout(false);
  }

  #endregion

  private ListBox SpecBox;
  private Button LoadButton;
  private Button ActualCancelButton;
}
