using System;
using System.Windows;

namespace SerialSenderApp;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
  [STAThread]
  public new int Run ()
  {
    MainWindow mw = new();
    mw.InitializeComponent();
    _ = mw.Activate();
    return base.Run();
  }
}

