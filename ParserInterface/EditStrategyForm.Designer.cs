namespace ParserInterface;

partial class EditStrategyForm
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
    XMLBox = new TextBox();
    this.SaveButton = new Button();
    this.TabControl = new TabControl();
    this.FormTab = new TabPage();
    XMLTab = new TabPage();
    this.TabControl.SuspendLayout();
    XMLTab.SuspendLayout();
    SuspendLayout();
    // 
    // XMLBox
    // 
    XMLBox.Location = new Point(0, 6);
    XMLBox.Multiline = true;
    XMLBox.Name = "XMLBox";
    XMLBox.Size = new Size(876, 451);
    XMLBox.TabIndex = 0;
    XMLBox.TextChanged += XMLBox_TextChanged;
    // 
    // SaveButton
    // 
    this.SaveButton.Location = new Point(808, 559);
    this.SaveButton.Name = "SaveButton";
    this.SaveButton.Size = new Size(94, 29);
    this.SaveButton.TabIndex = 1;
    this.SaveButton.Text = "Save";
    this.SaveButton.UseVisualStyleBackColor = true;
    // 
    // TabControl
    // 
    this.TabControl.Controls.Add(this.FormTab);
    this.TabControl.Controls.Add(XMLTab);
    this.TabControl.Location = new Point(12, 12);
    this.TabControl.Name = "TabControl";
    this.TabControl.SelectedIndex = 0;
    this.TabControl.Size = new Size(890, 541);
    this.TabControl.TabIndex = 2;
    // 
    // FormTab
    // 
    this.FormTab.Location = new Point(4, 29);
    this.FormTab.Name = "FormTab";
    this.FormTab.Padding = new Padding(3);
    this.FormTab.Size = new Size(882, 508);
    this.FormTab.TabIndex = 0;
    this.FormTab.Text = "From Parameters";
    this.FormTab.UseVisualStyleBackColor = true;
    // 
    // XMLTab
    // 
    XMLTab.Controls.Add(XMLBox);
    XMLTab.Location = new Point(4, 29);
    XMLTab.Name = "XMLTab";
    XMLTab.Padding = new Padding(3);
    XMLTab.Size = new Size(882, 508);
    XMLTab.TabIndex = 1;
    XMLTab.Text = "From XML";
    XMLTab.UseVisualStyleBackColor = true;
    // 
    // EditStrategyForm
    // 
    AutoScaleDimensions = new SizeF(8F, 20F);
    AutoScaleMode = AutoScaleMode.Font;
    ClientSize = new Size(914, 600);
    Controls.Add(this.TabControl);
    Controls.Add(this.SaveButton);
    Margin = new Padding(3, 4, 3, 4);
    Name = "EditStrategyForm";
    Text = "Edit Strategy";
    this.TabControl.ResumeLayout(false);
    XMLTab.ResumeLayout(false);
    XMLTab.PerformLayout();
    ResumeLayout(false);
  }

  #endregion

  private TextBox XMLBox;
  private Button SaveButton;
  private TabControl TabControl;
  private TabPage FormTab;
  private TabPage XMLTab;
}
