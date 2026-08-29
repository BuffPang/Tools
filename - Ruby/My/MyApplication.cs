using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

#nullable disable
namespace Ruby___Item_Editor.My;

[GeneratedCode("MyTemplate", "10.0.0.0")]
[EditorBrowsable(EditorBrowsableState.Never)]
internal class MyApplication : WindowsFormsApplicationBase
{
  [STAThread]
  [EditorBrowsable(EditorBrowsableState.Advanced)]
  [DebuggerHidden]
  [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
  internal static void Main(string[] Args)
  {
    try
    {
      Application.SetCompatibleTextRenderingDefault(WindowsFormsApplicationBase.UseCompatibleTextRendering);
    }
    finally
    {
    }
    MyProject.Application.Run(Args);
  }

  private void RubyStartupNextInstance(object sender, StartupNextInstanceEventArgs e)
  {
    int num = (int) MessageBox.Show("The application is already running.", "Ruby", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
  }

  private void RubyUnhandledException(object sender, Microsoft.VisualBasic.ApplicationServices.UnhandledExceptionEventArgs e)
  {
    int num = (int) MessageBox.Show("Error: " + e.Exception.Message, "Ruby", MessageBoxButtons.OK, MessageBoxIcon.Hand);
  }

  [DebuggerStepThrough]
  public MyApplication()
    : base(AuthenticationMode.Windows)
  {
    this.StartupNextInstance += new StartupNextInstanceEventHandler(this.RubyStartupNextInstance);
    this.UnhandledException += new Microsoft.VisualBasic.ApplicationServices.UnhandledExceptionEventHandler(this.RubyUnhandledException);
    this.IsSingleInstance = true;
    this.EnableVisualStyles = true;
    this.SaveMySettingsOnExit = true;
    this.ShutdownStyle = ShutdownMode.AfterMainFormCloses;
  }

  [DebuggerStepThrough]
  protected override void OnCreateMainForm() => this.MainForm = (Form) MyProject.Forms.ItemEditor;
}
