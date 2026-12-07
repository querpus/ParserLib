using System.ComponentModel;
using System.IO;
using System.Reflection;

using Parser;

namespace ParserInterface;

public partial class ChooseSpec : Form
{
  private Library LibRef { get; }
  [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
  internal Spec? SelectedSpec { get; set; }

  public ChooseSpec ()
  {
    InitializeComponent();

    foreach (string file in Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory, "*.dll"))
    {
      _ = Assembly.LoadFrom(file);
    }

    LibRef = Library.InitializeLibrary(AppDomain.CurrentDomain);
  }

  private void ChooseSpec_Load (object sender, EventArgs e)
  {
    SpecBox.Items.Clear();
    SpecBox.Items.AddRange([.. LibRef.Values.Select(static spec => spec.Name)]);
    SpecBox.Refresh();
  }

  private void SpecBox_SelectedIndexChanged (object sender, EventArgs e)
  {
    if (SpecBox.SelectedIndex >= 0)
    {
      SelectedSpec = LibRef[SpecBox.Text];
      LoadButton.Enabled = true;
    }
    else
    {
      SelectedSpec = null;
      LoadButton.Enabled = false;
    }
  }

  private void LoadButton_Click (object sender, EventArgs e)
  {
    DialogResult = SelectedSpec is not null ? DialogResult.OK : DialogResult.Cancel;
    Close();
  }

  private void CancelButton_Click (object sender, EventArgs e)
  {
    DialogResult = DialogResult.Cancel;
    Close();
  }
}
